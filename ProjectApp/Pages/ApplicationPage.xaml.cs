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
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class ApplicationPage : Page
    {

        public ApplicationPage()
        {
            InitializeComponent();
            Loaded += ApplicationPage_Loaded;
        }

        private int? initialVacancyId;

        public ApplicationPage(int vacancyId) : this()
        {
            initialVacancyId = vacancyId;
        }

        private void ApplicationPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin || CurrentUser.IsManager)
            {
                PageHeading.Text = "Заявки на вакансии";
                PageSubtitle.Text = "Рассмотрение заявок и оформление сотрудников";
                CandidateActions.Visibility = Visibility.Collapsed;
                StaffActions.Visibility = Visibility.Visible;
                RefreshApplications();
                return;
            }

            try
            {
                LoadVacancies();

                RefreshApplications();
                if (initialVacancyId.HasValue)
                {
                    var vacancyId = initialVacancyId.Value;
                    initialVacancyId = null;
                    OpenApplicationForm(vacancyId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке страницы: " + ex.Message);
            }
        }

        private void LoadVacancies()
        {
            try
            {
                var vacancies = ApplicationHelper.GetAvailableVacancies();
                var previous = ComboVacancies.SelectedItem as VacancyViewModel;
                ComboVacancies.ItemsSource = vacancies;

                if (vacancies.Count > 0)
                {
                    ComboVacancies.SelectedItem = vacancies.FirstOrDefault(v => v.VacancyID == previous?.VacancyID)
                        ?? vacancies[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке вакансий: " + ex.Message);
            }
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            var vacancy = ComboVacancies.SelectedItem as VacancyViewModel;
            OpenApplicationForm(vacancy?.VacancyID);
        }

        private void OpenApplicationForm(int? vacancyId)
        {
            if (!CurrentUser.IsCandidate)
                return;

            ShowApplicationForm(new Carts.JobApplicationPage(vacancyId), "Заявка на работу");
        }

        private void ViewApplication_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsCandidate)
                return;

            var application = ApplicationsDataGrid.SelectedItem as ApplicationViewModel;
            if (application == null)
            {
                MessageBox.Show("Выберите заявку в таблице.");
                return;
            }

            ShowApplicationForm(new Carts.JobApplicationPage(readOnlyApplicationId: application.ApplicationID),
                "Просмотр заявки");
        }

        private void ShowApplicationForm(Carts.JobApplicationPage page, string title)
        {
            var dialog = new Window
            {
                Title = title,
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 550,
                Height = Math.Min(650, SystemParameters.WorkArea.Height),
                MinHeight = 420,
                ShowInTaskbar = false,
                Content = new Frame
                {
                    NavigationUIVisibility = System.Windows.Navigation.NavigationUIVisibility.Hidden,
                    Content = page
                }
            };

            dialog.PreviewKeyDown += (window, args) =>
            {
                if (args.Key != System.Windows.Input.Key.Escape)
                    return;

                args.Handled = true;
                dialog.Close();
            };
            page.ApplicationHost = dialog;
            if (dialog.ShowDialog() == true)
                RefreshApplications();
        }

        private void OpenApplication_Click(object sender, RoutedEventArgs e)
        {
            var application = ApplicationsDataGrid.SelectedItem as ApplicationViewModel;
            if (application == null)
            {
                MessageBox.Show("Выберите заявку в таблице.");
                return;
            }

            var dialog = new Carts.InterviewWorkflowWindow(application.ApplicationID)
            {
                Owner = Window.GetWindow(this)
            };
            dialog.ShowDialog();
            RefreshApplications();
        }

        private void ManageApplications_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            SectionNavigation.ShowCard(this, new Carts.JobApplicationPage(), "Управление заявками");
            RefreshApplications();
        }

        private void RefreshStaffApplications_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsCandidate)
                LoadVacancies();
            RefreshApplications();
        }

        public void RefreshApplications()
        {
            var selected = ApplicationsDataGrid.SelectedItem as ApplicationViewModel;
            var applications = ApplicationHelper.GetAllApplications();
            ApplicationsDataGrid.ItemsSource = applications;
            ApplicationsDataGrid.SelectedItem = applications.FirstOrDefault(a => a.ApplicationID == selected?.ApplicationID);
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
    }
}
