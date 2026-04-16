using System.Windows.Controls;
using Fitnes.Services;
using Fitnes.ViewModels;

namespace Fitnes.Views
{
    public partial class StatsPage : Page
    {
        public StatsPage(FitnessCenterService service)
        {
            InitializeComponent();
            DataContext = new StatsPageViewModel(service);
        }
    }
}