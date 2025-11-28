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
    /// Логика взаимодействия для ManagerEditRequest.xaml
    /// </summary>
    public partial class ManagerEditRequest : Page
    {
        private Request _selected_request;
        private User _manager_user;
        public ManagerEditRequest(Request request, User manager_user)
        {
            _selected_request = request;
            _manager_user = manager_user;   
            InitializeComponent();
            LoadRequestData();
        }

        private void Btn_back_Click(object sender, RoutedEventArgs e)
        {
            FrameApp.FrameApp.frmObj.Navigate(new Pages.Manager.ManagerViewPage(_manager_user));
        }

        private async void LoadRequestData()
        {
            if (_selected_request != null)
            {
                Txb_Tech.Text = _selected_request.Tech.ClimateTechModel;
                Txb_Problem.Text = _selected_request.ProblemDescryption.ToString();
                Txb_Client.Text = _selected_request.Client.Phone;
        
            }

            List<User> users = await ApiClient.GetTAsync<List<User>>("User");
            List<User> masters = users.Where(u => u.UserTypeId == 2 && u.UserId !=12).ToList();

            Cmb_Master.SelectedValuePath = "UserId";
            Cmb_Master.DisplayMemberPath = "Surname";
            Cmb_Master.ItemsSource = masters;

        }

        private async void Btn_cozdat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Btn_cozdat.IsEnabled = false;
                Btn_cozdat.Content = "Обработка...";

                CreateRequest updateRequest = new CreateRequest
                {
                    StartDate = _selected_request.StartDate,
                    TechId = _selected_request.TechId,
                    ProblemDescryption = _selected_request.ProblemDescryption,
                    CompletionDate = _selected_request.CompletionDate,
                    MasterId = (int)Cmb_Master.SelectedValue,
                    ClientId = _selected_request.ClientId,
                    RequestStatusId = 1
                };

                await ApiClient.PutAsync($"Request/{_selected_request.RequestId}", updateRequest);

  

            }
            finally
            {
                Btn_cozdat.IsEnabled = true;
                Btn_cozdat.Content = "Оформить заявку";
                FrameApp.FrameApp.frmObj.Navigate(new Pages.Manager.ManagerViewPage(_manager_user));
            }
        }
    }
}
