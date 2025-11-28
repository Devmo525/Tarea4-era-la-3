namespace Tarea3.Data
{
    public static class SensorRepository
    {
        private static SensorDatabase? _database;

        public static SensorDatabase Database
        {
            get
            {
                if (_database == null)
                {
                    string dbPath = Path.Combine(FileSystem.AppDataDirectory, "sensordata.db3");
                    _database = new SensorDatabase(dbPath);
                }
                return _database;
            }
        }
    }
}
