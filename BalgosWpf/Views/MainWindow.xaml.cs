using BalgosWpf.ViewModels;
using System.Windows;

namespace BalgosWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
