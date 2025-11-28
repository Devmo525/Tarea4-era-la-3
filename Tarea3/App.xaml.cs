using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Tarea3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // Nuevo método para inicializar la página principal en .NET 9
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage());
        }
    }
}
