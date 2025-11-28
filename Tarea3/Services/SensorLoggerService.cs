using Tarea3.Models;
using Tarea3.Data;

namespace Tarea3.Services
{
    public class SensorLoggerService
    {
        private CancellationTokenSource _cts = new();

        public void StartLogging(Func<SensorData> dataSource)
        {
            Task.Run(async () =>
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    var data = dataSource();
                    await SensorRepository.Database.InsertSensorData(data);
                    await Task.Delay(10000); // 10s
                }
            }, _cts.Token);
        }

        public void StopLogging() => _cts.Cancel();
    }
}
