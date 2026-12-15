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
    public partial class CandidatePage : Page
    {
        public CandidatePage()
        {
            InitializeComponent();
            Loaded += CandidatePage_Loaded;
        }

        private void CandidatePage_Loaded(object sender, RoutedEventArgs e)
        {
            try { LoadCandidates(); }
            catch (Exception ex) { MessageBox.Show("Не удалось загрузить кандидатов: " + ex.GetBaseException().Message); }
        }

        private void LoadCandidates()
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            using (var db = new DatabaseApplicationPersonalEntities())
            {
                string search = TxtSearch.Text.Trim();
                var candidates = db.Candidates
                    .Include(c => c.Users)
                    .Where(c => c.Users.RoleID == 3)
                    .Where(c => search == "" || c.FirstName.Contains(search) || c.LastName.Contains(search))
                    .OrderBy(c => c.LastName)
                    .ThenBy(c => c.FirstName)
                    .Select(c => new
                    {
                        c.CandidateID,
                        c.FirstName,
                        c.LastName,
                        Email = c.Users.Email,
                        c.Phone,
                        Experience = c.Applications.OrderByDescending(a => a.ApplicationDate)
                            .ThenByDescending(a => a.ApplicationID).Select(a => a.Experience).FirstOrDefault()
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
            NavigationService.Navigate(new ApplicationPage());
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
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            SectionNavigation.ShowCard(this, new Carts.CandidatePage(), "Кандидаты");
            CandidatePage_Loaded(this, e);
        }

        private void BtnViewCandidate_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            if (!(CandidatesDataGrid.SelectedValue is int candidateId))
            {
                MessageBox.Show("Выберите кандидата.");
                return;
            }

            var dialog = new Windows.EditCandidateWindow(candidateId) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true)
                CandidatePage_Loaded(this, e);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
                CandidatePage_Loaded(this, e);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            CandidatePage_Loaded(this, e);
        }
    }
}
