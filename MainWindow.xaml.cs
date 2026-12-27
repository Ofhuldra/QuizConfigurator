using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuizConfigurator.ViewModels;
using System.ComponentModel;


namespace QuizConfigurator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        
        private readonly MainWindowViewModel _viewModel = new MainWindowViewModel();
        private bool _isSaved;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;
            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.LoadPacksAsync();
        }

        private async void MainWindow_Closing(object? sender, CancelEventArgs e)
        {
            if (_isSaved)
                return;
            e.Cancel = true;
            await _viewModel.SavePacksAsync();
            _isSaved = true;
            Close();
        }
    }
}