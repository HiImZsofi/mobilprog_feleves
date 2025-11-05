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
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<LocationRecord>().Wait();
            _database.CreateTableAsync<NoteRecord>().Wait();
        }

        public Task<int> SaveLocationAsync(LocationRecord record)
        {
            return _database.InsertAsync(record);
        }

        public Task<int> SaveNoteAsync(NoteRecord note)
        {
            return _database.InsertAsync(note);
        }

        public Task<List<LocationRecord>> GetLocationsAsync()
        {
            return _database.Table<LocationRecord>().ToListAsync();
        }

        public async Task<List<(LocationRecord, NoteRecord)>> GetAllWithNotesAsync()
        {
            var locations = await _database.Table<LocationRecord>().ToListAsync();
            var notes = await _database.Table<NoteRecord>().ToListAsync();

            var result = from loc in locations
                         join n in notes on loc.Id equals n.LocationRecordId into ln
                         from note in ln.DefaultIfEmpty()
                         orderby loc.Timestamp descending
                         select (loc, note);

            return result.ToList();
        }
    }
}
