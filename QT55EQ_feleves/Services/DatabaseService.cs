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
        }

        public Task<int> SaveLocationAsync(LocationRecord record)
        {
            return _database.InsertAsync(record);
        }

        public Task<List<LocationRecord>> GetLocationsAsync()
        {
            return _database.Table<LocationRecord>().ToListAsync();
        }
    }
}
