using BestWPF.API;
using System.Windows;
using System.Windows.Controls;
using BestWPF.API.Models;
using System.Diagnostics;
using System.Windows.Input;
using BestWPF.FrameApp;

namespace BestWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Btn_login.Focus();
            Txb_login.Text = "login1";
            Psb_password.Password = "pass1";
        }

        private async void Btn_login_Click(object sender, RoutedEventArgs e)
        {
            LoginUser loginUser = new LoginUser
            {
                Login = Txb_login.Text,
                Password = Psb_password.Password,
            };

            try
            {

                Btn_login.IsEnabled = false;
                Btn_login.Content = "Загрузка...";

                User user = await ApiClient.PostAsync<User>("User/login", loginUser);

                if (user == null)
                {
                    MessageBox.Show("Введён неверный пароль или логин! Проверьте данные");
                    return;
                }

                if (user.UserTypeId == 4)
                {
                    FrameApp.FrameApp.frmObj.Navigate(new Pages.Client.ClientViewPage(user));
                }
                else if (user.UserTypeId == 1)
                {
                    FrameApp.FrameApp.frmObj.Navigate(new Pages.Manager.ManagerViewPage(user));
                }
                else if (user.UserTypeId == 2)
                {
                    FrameApp.FrameApp.frmObj.Navigate(new Pages.Master.MasterView(user));
                }
                else
                {
                    MessageBox.Show("Много чё хочешь иди НАХ УУУЙ");
                } 

            }
            finally
            {
                Btn_login.IsEnabled = true;
                Btn_login.Content = "Войти";
            }
        }

        private void Txb_login_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                Psb_password.Focus();
            }
        }
    }
}
