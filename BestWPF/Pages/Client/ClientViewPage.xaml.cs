using BestWPF.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BestWPF.Pages.Client
{
    /// <summary>
    /// Логика взаимодействия для ClientViewPage.xaml
    /// </summary>
    public partial class ClientViewPage : Page
    {
        private User _client_user;
        public ClientViewPage(User client_user)
        {
            _client_user = client_user;
            InitializeComponent();

            Txb_ClientName.Text=($"{_client_user.Name} {_client_user.Surname} {_client_user.Patronymic}");
            LoadListRequests();
        }

        private void Btn_NewRequest_Click(object sender, RoutedEventArgs e)
        {
            FrameApp.FrameApp.frmObj.Navigate(new Pages.Client.ClientAddRequestPage(_client_user));
        }

        private async void LoadListRequests()
        {
            int valya = _client_user.UserId;

            List<Request> list_requests = await API.ApiClient.GetTAsync<List<Request>>($"Request/{_client_user.UserId}/requests");
            Dg_Requests.ItemsSource = list_requests;
        }

        private void Btn_back_Click(object sender, RoutedEventArgs e)
        {
            FrameApp.FrameApp.frmObj.Navigate(new Pages.LoginPage());
        }
    }
}
