using SQLite;

namespace Tarea3.Models
{
    public class SensorData
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public double AccelX { get; set; }
        public double AccelY { get; set; }
        public double AccelZ { get; set; }

        public double GyroX { get; set; }
        public double GyroY { get; set; }
        public double GyroZ { get; set; }

        public double CompassHeading { get; set; }

        public double Pressure { get; set; } // Barómetro

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
