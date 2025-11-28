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

namespace BestWPF.Pages.Client
{
    /// <summary>
    /// Логика взаимодействия для ClientAddRequestPage.xaml
    /// </summary>
    public partial class ClientAddRequestPage : Page
    {
        private User _client_user;
        public ClientAddRequestPage(User client_user)
        {
            _client_user = client_user;
            InitializeComponent();
            LoadTechType();

        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Btn_cozdat.IsEnabled = false;
                Btn_cozdat.Content = "Загрузка...";

                CreateTech createTech = new CreateTech
                {
                    ClimateTechModel = Txb_Tech.Text,
                    TechTypeId = (int)Cmb_TypeTech.SelectedValue,
                };

                Tech newTech = await ApiClient.PostAsync<Tech>("Tech", createTech);



                CreateRequest createRequest = new CreateRequest
                {
                    StartDate = DateTime.Now.ToString(),
                    TechId = newTech.TechId,
                    ProblemDescryption = Txb_Problem.Text,
                    RequestStatusId = 3,
                    MasterId = 12,
                    ClientId = _client_user.UserId,
                };

                Request newRequest = await ApiClient.PostAsync<Request>("Request", createRequest);

                
            }
            finally
            {
                Btn_cozdat.IsEnabled = true;
                Btn_cozdat.Content = "Создать";
                FrameApp.FrameApp.frmObj.Navigate(new Pages.Client.ClientViewPage(_client_user));
            }

            
        }

        private async void LoadTechType()
        {
            Cmb_TypeTech.SelectedValuePath = "TechTypeId";
            Cmb_TypeTech.DisplayMemberPath = "ClimateTechType";
            Cmb_TypeTech.ItemsSource = await ApiClient.GetTAsync<List<TechType>>("TechType");
        }
    }
}
