using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для CandidatePage.xaml
    /// </summary>
    public partial class CandidatePage : Page
    {
        public CandidatePage()
        {
            InitializeComponent();
            Loaded += CandidatePage_Loaded;
        }

        private void CandidatePage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCandidates();
        }

        private void LoadCandidates()
        {
            using (var db = new DatabaseApplicationPersonalEntities())
            {
                string search = TxtSearch.Text.Trim();
                var candidates = db.Candidates
                    .Include(c => c.Users)
                    .Where(c => search == "" || c.FirstName.Contains(search) || c.LastName.Contains(search))
                    .OrderBy(c => c.LastName)
                    .ThenBy(c => c.FirstName)
                    .ToList()
                    .Select(c => new
                    {
                        c.CandidateID,
                        c.FirstName,
                        c.LastName,
                        Email = c.Users.Email,
                        c.Phone,
                        c.Experience
                    })
                    .ToList();

                CandidatesDataGrid.ItemsSource = candidates;
            }
        }


        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void VacanciesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new VacationPage());
        }

        private void CandidatesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CandidatePage());
        }

        private void ApplicationsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(
                (ProjectApp.Helpers.CurrentUser.IsAdmin || ProjectApp.Helpers.CurrentUser.IsManager)
                    ? (Page)new Carts.JobApplicationPage()
                    : new ApplicationPage());
        }

        private void InterviewsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterviewsPage());
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new WorkerPage());
        }

        private void DepartmentsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OtgelPage());
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminPanelPage());
        }

        private void ManagerButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ManagerPanelPage());
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProfilePage());
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage.LoginPage());
        }

        private void BtnCandidateApplications_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new  Carts.CandidatePage());
        }

        private void BtnViewCandidate_Click(object sender, RoutedEventArgs e)
        {
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
                LoadCandidates();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadCandidates();
        }
    }
}
