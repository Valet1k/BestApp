using BestWPF.API;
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

namespace BestWPF.Pages.Manager
{
    /// <summary>
    /// Логика взаимодействия для ManagerViewPage.xaml
    /// </summary>
    public partial class ManagerViewPage : Page
    {
        private User _manager_user;
        public ManagerViewPage(User manager_user)
        {
            _manager_user = manager_user;
            InitializeComponent();
            LoadDataGrid();
            
        }

        private async void LoadDataGrid()
        {
            Dg_ViewManader.ItemsSource = await ApiClient.GetTAsync<List<Request>>("Request");
        }

        private async void LoadDataGrid_OnlyNewRequest()
        {
            List<Request> list_requests = await ApiClient.GetTAsync<List<Request>>("Request");
            List<Request> filteredRequests = list_requests.Where(r => r.RequestStatusId == 3).ToList();
            Dg_ViewManader.ItemsSource = filteredRequests;
        }

        private async void Btn_Dg_edit_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            var selectedRequest = button.DataContext as Request;
            if (selectedRequest != null)
            {
                FrameApp.FrameApp.frmObj.Navigate(new ManagerEditRequest(selectedRequest, _manager_user));
            }
        }

        private void Btn_back_Click(object sender, RoutedEventArgs e)
        {
            FrameApp.FrameApp.frmObj.Navigate(new Pages.LoginPage());
        }

        private void Chb_only_new_requests_Checked(object sender, RoutedEventArgs e)
        {
          
                Btn_back.IsEnabled = false;
                LoadDataGrid_OnlyNewRequest();
                Btn_back.IsEnabled = true;
            
        }

        private void Chb_only_new_requests_Unchecked(object sender, RoutedEventArgs e)
        {
            Btn_back.IsEnabled = false;
            LoadDataGrid();
            Btn_back.IsEnabled = true;
        }
    }
}
