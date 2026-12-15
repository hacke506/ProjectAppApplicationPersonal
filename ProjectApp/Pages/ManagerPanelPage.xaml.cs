using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class ManagerPanelPage : Page
    {
        private int currentUserId;
        private string currentRole = "";

        // Используем ApplicationViewModel из Helper вместо локального класса
        private List<ApplicationViewModel> applications =
            new List<ApplicationViewModel>();

        public ManagerPanelPage()
        {
            InitializeComponent();
            Loaded += ManagerPanelPage_Loaded;
        }

        // Инициализация страницы

        private void ManagerPanelPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(
                    new AuthPage.LoginPage());
                return;
            }

            currentUserId = CurrentUser.User.UserID;

            LoadUserRole();
        }

        // Определение роли пользователя

        private void LoadUserRole()
        {
            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.FirstOrDefault(
                        u => u.UserID == currentUserId &&
                             u.IsActive);

                    if (user == null)
                    {
                        CurrentUser.Clear();

                        NavigationService.Navigate(
                            new AuthPage.LoginPage());

                        return;
                    }

                    var role = db.Roles.FirstOrDefault(
                        r => r.RoleID == user.RoleID);

                    if (role == null)
                    {
                        MessageBox.Show("Роль пользователя не найдена.");
                        return;
                    }

                    currentRole = role.RoleName;

                    if (currentRole != "HR-менеджер" &&
                        currentRole != "Администратор")
                    {
                        MessageBox.Show(
                            "У вас нет доступа к менеджер-панели.");

                        NavigationService.Navigate(new HomePage());
                        return;
                    }
                }

                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка определения пользователя:\n" + ex.Message);
            }
        }

        // Загрузка заявок

        private void LoadApplications()
        {
            try
            {
                // Используем новый ApplicationHelper для безопасной загрузки
                applications = ApplicationHelper.GetAllApplications()
                    .OrderByDescending(a => a.ApplicationDate)
                    .ToList();

                ManagerApplicationsDataGrid.ItemsSource = applications;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить заявки:\n" + ex.Message);
            }
        }

        // Поиск

        private void TxtSearch_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (applications == null)
                return;

            string search = TxtSearch.Text.Trim();

            ManagerApplicationsDataGrid.ItemsSource =
                applications.Where(a =>
                    (a.CandidateName ?? "")
                    .IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||

                    (a.VacancyName ?? "")
                    .IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||

                    a.ApplicationID.ToString().Contains(search)
                ).ToList();
        }

        // Обновление

        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadApplications();
        }

        // Модель для отображения данных уже определена в ApplicationHelper

        // Навигация

        private void HomeButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void VacanciesButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new VacationPage());
        }

        private void CandidatesButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Carts.CandidatePage());
        }

        private void ApplicationsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Carts.JobApplicationPage());
        }

        private void InterviewsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterviewsPage());
        }

        private void EmployeesButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new WorkerPage());
        }

        private void DepartmentsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OtgelPage());
        }

        private void AdminButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор")
                NavigationService.Navigate(new AdminPanelPage());
        }

        private void ManagerButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "HR-менеджер")
                LoadApplications();
        }

        private void ProfileButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProfilePage());
        }

        // Выход

        private void ExitButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CurrentUser.Clear();

                NavigationService.Navigate(
                    new AuthPage.LoginPage());

                while (NavigationService.CanGoBack)
                    NavigationService.RemoveBackEntry();
            }
        }

        private void StatisticButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Carts.StatisticHRPage()); 
        }
    }
}