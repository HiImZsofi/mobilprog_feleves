using QT55EQ_feleves.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QT55EQ_feleves.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;

        public DatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<ThreadRecord>().Wait();
            _db.CreateTableAsync<ReplyRecord>().Wait();
        }

        public Task<int> SaveThreadAsync(ThreadRecord thread)
            => _db.InsertAsync(thread);

        public Task<List<ThreadRecord>> GetThreadsAsync()
            => _db.Table<ThreadRecord>().OrderByDescending(t => t.Timestamp).ToListAsync();

        public Task<List<ThreadRecord>> SearchThreadsAsync(string keyword)
            => _db.Table<ThreadRecord>()
                  .Where(t => t.Title.Contains(keyword) || t.Content.Contains(keyword))
                  .ToListAsync();

        public Task<int> SaveReplyAsync(ReplyRecord reply)
            => _db.InsertAsync(reply);

        public Task<List<ReplyRecord>> GetRepliesForThreadAsync(int threadId)
            => _db.Table<ReplyRecord>()
                  .Where(r => r.ThreadId == threadId)
                  .OrderBy(r => r.Timestamp)
                  .ToListAsync();

        public Task<int> DeleteThreadAsync(ThreadRecord thread)
    => _db.DeleteAsync(thread);

        public async Task DeleteThreadWithRepliesAsync(ThreadRecord thread)
        {
            var replies = await _db.Table<ReplyRecord>()
                                   .Where(r => r.ThreadId == thread.Id)
                                   .ToListAsync();

            foreach (var reply in replies)
                await _db.DeleteAsync(reply);

            await _db.Table<ThreadRecord>().DeleteAsync(t => t.Id == thread.Id);
        }

        public Task<int> DeleteReplyAsync(ReplyRecord reply)
    => _db.DeleteAsync(reply);
    }
}
