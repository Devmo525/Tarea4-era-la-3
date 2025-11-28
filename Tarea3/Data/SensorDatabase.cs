using SQLite;
using Tarea3.Models;

namespace Tarea3.Data
{
    public class SensorDatabase
    {
        private readonly SQLiteAsyncConnection _db;

        public SensorDatabase(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<SensorData>().Wait();
        }

        public Task<int> InsertSensorData(SensorData data)
            => _db.InsertAsync(data);

        public Task<List<SensorData>> GetAllData()
            => _db.Table<SensorData>().OrderByDescending(x => x.Timestamp).ToListAsync();
    }
}
