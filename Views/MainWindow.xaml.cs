// Views/MainWindow.xaml.cs
using System.Windows;

namespace PhoneBookWpf.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // DataContext будет установлен из контейнера через App.xaml.cs
        }
    }
}