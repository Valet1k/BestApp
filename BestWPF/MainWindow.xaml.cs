using BestWPF.API;
using System.Windows;

namespace BestWPF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            ApiClient.Initialize("https://localhost:7169/api");
            InitializeComponent();
            FrameApp.FrameApp.frmObj = Main_Frame;
            FrameApp.FrameApp.frmObj.Navigate(new Pages.LoginPage());
        }
    }
}
