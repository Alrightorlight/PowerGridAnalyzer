using System.Windows.Controls;
using PowerGridAnalyzer.ViewModels;

namespace PowerGridAnalyzer.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}