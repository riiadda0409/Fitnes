using System.Windows;
using Fitnes.Services;

namespace Fitnes
{
    public partial class App : Application
    {
        public FitnessCenterService Service { get; } = new();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            LocalizationService.SetLanguage("uk-UA");

            var window = new MainWindow(Service);
            window.Show();
        }
    }

}
