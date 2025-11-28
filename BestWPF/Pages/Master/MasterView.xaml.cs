using BestWPF.API;
using BestWPF.API.Models;
using BestWPF.Pages.Manager;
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

namespace BestWPF.Pages.Master
{
    /// <summary>
    /// Логика взаимодействия для MasterView.xaml
    /// </summary>
    public partial class MasterView : Page
    {
        private User _master_user;
        public MasterView(User master_user)
        {
            InitializeComponent();
            _master_user = master_user;
            LoadDataGrid();
        }

        private async void LoadDataGrid()
        {
            List<Request> listRequest = await ApiClient.GetTAsync<List<Request>>("Request");

            List<Request> filteredRequests = listRequest.Where(r => r.MasterId == _master_user.UserId && r.RequestStatusId == 1).ToList();

            Dg_ViewMaster.ItemsSource = filteredRequests;
        }

        private async void Btn_Dg_edit_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            var selectedRequest = button.DataContext as Request;
            if (selectedRequest != null)
            {
                button.IsEnabled = false;
                button.Content = "Обработка...";

                CreateRequest updateRequest = new CreateRequest
                {
                    StartDate = selectedRequest.StartDate,
                    TechId = selectedRequest.TechId,
                    ProblemDescryption = selectedRequest.ProblemDescryption,
                    CompletionDate = DateTime.Now.ToString(),
                    MasterId = selectedRequest.MasterId,
                    ClientId = selectedRequest.ClientId,
                    RequestStatusId = 2
                };

                await ApiClient.PutAsync($"Request/{selectedRequest.RequestId}", updateRequest);

                LoadDataGrid();
            }
        }

      

        private void Btn_back_Click(object sender, RoutedEventArgs e)
        {
            FrameApp.FrameApp.frmObj.Navigate(new Pages.LoginPage());
        }
    }
}
