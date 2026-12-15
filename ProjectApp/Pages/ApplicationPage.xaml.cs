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
    /// <summary>
    /// Логика взаимодействия для ApplicationPage.xaml
    /// </summary>
    public partial class ApplicationPage : Page
    {
        // Переменная для хранения ID текущего кандидата (если пользователь - кандидат)
        private int? currentCandidateID = null;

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
            try
            {
                // Пытаемся получить CandidateID текущего пользователя
                GetCurrentUserCandidateID();

                // Загружаем доступные вакансии в ComboBox
                LoadVacancies();

                // Загружаем заявки пользователя
                LoadUserApplications();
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

        /// <summary>
        /// Получает CandidateID для текущего авторизованного пользователя
        /// </summary>
        private void GetCurrentUserCandidateID()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var candidate = db.Candidates.FirstOrDefault(
                        c => c.UserID == Helpers.CurrentUser.User.UserID);

                    if (candidate != null)
                    {
                        currentCandidateID = candidate.CandidateID;
                    }
                }
            }
            catch (Exception ex)
            {
                // Если пользователь не кандидат, это допустимо
                System.Diagnostics.Debug.WriteLine("Пользователь не явля ется кандидатом: " + ex.Message);
            }
        }

        /// <summary>
        /// Загружает список доступных вакансий в ComboBox
        /// </summary>
        private void LoadVacancies()
        {
            try
            {
                var vacancies = ApplicationHelper.GetAvailableVacancies();
                ComboVacancies.ItemsSource = vacancies;

                if (vacancies.Count > 0)
                {
                    ComboVacancies.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке вакансий: " + ex.Message);
            }
        }

        /// <summary>
        /// Загружает заявки текущего пользователя-кандидата
        /// </summary>
        private void LoadUserApplications()
        {
            try
            {
                if (currentCandidateID.HasValue)
                {
                    var allApplications = ApplicationHelper.GetAllApplications();

                    // Фильтруем только заявки текущего кандидата
                    var userApplications = allApplications
                        .Where(a => a.CandidateID == currentCandidateID.Value)
                        .ToList();

                    ApplicationsDataGrid.ItemsSource = userApplications;
                }
                else
                {
                    // Если пользователь не кандидат, показываем пустой список
                    ApplicationsDataGrid.ItemsSource = new List<ApplicationViewModel>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заявок: " + ex.Message);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Подать заявку"
        /// </summary>
        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            var vacancy = ComboVacancies.SelectedItem as VacancyViewModel;
            OpenApplicationForm(vacancy?.VacancyID);
        }

        private void OpenApplicationForm(int? vacancyId)
        {
            if (!CurrentUser.IsCandidate)
                return;

            var page = new Carts.JobApplicationPage(vacancyId);
            var dialog = new Window
            {
                Title = "Заявка на работу",
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 550,
                Height = 650,
                MinHeight = 420,
                ShowInTaskbar = false,
                Content = new Frame
                {
                    NavigationUIVisibility = System.Windows.Navigation.NavigationUIVisibility.Hidden,
                    Content = page
                }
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

        public void RefreshApplications()
        {
            GetCurrentUserCandidateID();
            LoadUserApplications();
        }

        // ============= Навигация =============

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