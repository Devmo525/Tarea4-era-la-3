using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel;

using Timer = System.Timers.Timer;

namespace Tarea3
{
    public partial class MainPage : ContentPage
    {
        // Historial en memoria (muestras de los últimos 10 segundos)
        private readonly List<SensorSample> historial = new();
        private readonly object histLock = new();

        private Timer? sampleTimer;

        // Variables que contienen la última lectura 
        private string currentAccel = "X: 0, Y: 0, Z: 0";
        private string currentGyro = "X: 0, Y: 0, Z: 0";
        private string currentCompass = "Heading: 0°";
        private string currentBaro = "Presión: 0 hPa";

        public MainPage()
        {
            InitializeComponent();

        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Pedir permisos genéricos de sensores 
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.Sensors>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.Sensors>();
                }

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permisos", "No se concedieron permisos de sensores.", "OK");
                    return;
                }
            }
            catch
            {
                // En dispositivos que no piden permisos explícitos puede lanzar; no bloquea
            }

            StartSensors();
            StartSamplingTimer();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            StopSamplingTimer();
            StopSensors();
        }

        //  SENSORES =========================
        private void StartSensors()
        {
            // ACELERÓMETRO
            if (Accelerometer.Default?.IsSupported ?? false)
            {
                Accelerometer.Default.ReadingChanged += Accelerometer_ReadingChanged;
                Accelerometer.Default.Start(SensorSpeed.UI);
            }
            else
            {
                AccelLabel.Text = "Acelerómetro no soportado";
            }

            // GIROSCOPIO
            if (Gyroscope.Default?.IsSupported ?? false)
            {
                Gyroscope.Default.ReadingChanged += Gyroscope_ReadingChanged;
                Gyroscope.Default.Start(SensorSpeed.UI);
            }
            else
            {
                GyroLabel.Text = "Giroscopio no soportado";
            }

            // BRÚJULA
            if (Compass.Default?.IsSupported ?? false)
            {
                Compass.Default.ReadingChanged += Compass_ReadingChanged;
                Compass.Default.Start(SensorSpeed.UI);
            }
            else
            {
                CompassLabel.Text = "Brújula no soportada";
            }

            // BARÓMETRO
            if (Barometer.Default?.IsSupported ?? false)
            {
                Barometer.Default.ReadingChanged += Barometer_ReadingChanged;
                Barometer.Default.Start(SensorSpeed.UI);
            }
            else
            {
                BarometerLabel.Text = "Barómetro no soportado";
            }
        }

        private void StopSensors()
        {
            try
            {
                if (Accelerometer.Default?.IsSupported ?? false)
                {
                    Accelerometer.Default.ReadingChanged -= Accelerometer_ReadingChanged;
                    Accelerometer.Default.Stop();
                }
            }
            catch { }

            try
            {
                if (Gyroscope.Default?.IsSupported ?? false)
                {
                    Gyroscope.Default.ReadingChanged -= Gyroscope_ReadingChanged;
                    Gyroscope.Default.Stop();
                }
            }
            catch { }

            try
            {
                if (Compass.Default?.IsSupported ?? false)
                {
                    Compass.Default.ReadingChanged -= Compass_ReadingChanged;
                    Compass.Default.Stop();
                }
            }
            catch { }

            try
            {
                if (Barometer.Default?.IsSupported ?? false)
                {
                    Barometer.Default.ReadingChanged -= Barometer_ReadingChanged;
                    Barometer.Default.Stop();
                }
            }
            catch { }
        }

        // Actualizan labels y variables actuales =====
        private void Accelerometer_ReadingChanged(object? sender, AccelerometerChangedEventArgs e)
        {
            var v = e.Reading.Acceleration;
            var text = $"X: {v.X:F2}, Y: {v.Y:F2}, Z: {v.Z:F2}";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                AccelLabel.Text = text;
            });

            lock (histLock) { currentAccel = text; }
        }

        private void Gyroscope_ReadingChanged(object? sender, GyroscopeChangedEventArgs e)
        {
            var v = e.Reading.AngularVelocity;
            var text = $"X: {v.X:F2}, Y: {v.Y:F2}, Z: {v.Z:F2}";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                GyroLabel.Text = text;
            });

            lock (histLock) { currentGyro = text; }
        }

        private void Compass_ReadingChanged(object? sender, CompassChangedEventArgs e)
        {
            var text = $"Heading: {e.Reading.HeadingMagneticNorth:F2}°";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                CompassLabel.Text = text;
            });

            lock (histLock) { currentCompass = text; }
        }

        private void Barometer_ReadingChanged(object? sender, BarometerChangedEventArgs e)
        {
            var text = $"Presión: {e.Reading.PressureInHectopascals:F2} hPa";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                BarometerLabel.Text = text;
            });

            lock (histLock) { currentBaro = text; }
        }

        // TIMER DE MUESTREO =========================
        private void StartSamplingTimer()
        {
            // Si ya existe, reiniciar
            StopSamplingTimer();

            sampleTimer = new Timer(1000); // 1 s
            sampleTimer.AutoReset = true;
            sampleTimer.Elapsed += SampleTimer_Elapsed;
            sampleTimer.Start();
        }

        private void StopSamplingTimer()
        {
            if (sampleTimer != null)
            {
                sampleTimer.Elapsed -= SampleTimer_Elapsed;
                sampleTimer.Stop();
                sampleTimer.Dispose();
                sampleTimer = null;
            }
        }

        private void SampleTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            // Tomar snapshot de los valores actuales y añadir al historial
            SensorSample sample;
            lock (histLock)
            {
                sample = new SensorSample
                {
                    Timestamp = DateTime.Now,
                    Accelerometer = currentAccel,
                    Gyroscope = currentGyro,
                    Compass = currentCompass,
                    Barometer = currentBaro
                };

                historial.Add(sample);

                // Mantener solo los últimos 10 segundos
                var threshold = DateTime.Now.AddSeconds(-10);
                historial.RemoveAll(s => s.Timestamp < threshold);
            }
        }

        //  BOTÓN: Ver últimos 10s =========================
        private async void OnShowHistoryClicked(object sender, EventArgs e)
        {
            List<SensorSample> snapshot;
            lock (histLock)
            {
                snapshot = historial.ToList();
            }

            if (snapshot.Count == 0)
            {
                await DisplayAlert("Historial", "No hay muestras en los últimos 10 segundos.", "OK");
                return;
            }

            // Construir texto de salida 
            var texto = "Últimos 10 segundos:\n\n";
            foreach (var s in snapshot)
            {
                texto += $"[{s.Timestamp:HH:mm:ss}] \n" +
                         $"Acel: {s.Accelerometer}\n" +
                         $"Giro: {s.Gyroscope}\n" +
                         $"Bruj: {s.Compass}\n" +
                         $"Baro: {s.Barometer}\n\n";
            }

            await DisplayAlert("Historial (últimos 10s)", texto, "Cerrar");
        }
    }

    // Clase para almacenar una muestra
    public class SensorSample
    {
        public DateTime Timestamp { get; set; }
        public string Accelerometer { get; set; } = "";
        public string Gyroscope { get; set; } = "";
        public string Compass { get; set; } = "";
        public string Barometer { get; set; } = "";
    }
}
