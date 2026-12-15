using System;
using System.Windows;
using System.Windows.Controls;

namespace ProjectApp.Pages
{
    public partial class AdminPanelPage : Page
    {
        public AdminPanelPage()
        {
            InitializeComponent();
        }

        // =====================================
        // НАВИГАЦИЯ
        // =====================================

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


        private void TxtSearch_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            // Фильтрацию добавим после проверки
            // названий DataGrid и модели пользователей.
        }



        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            // Здесь будет обновление данных пользователей
            // из SQL Server.
        }



        private void ComboRoleFilter_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            // Здесь будет фильтрация пользователей
            // по выбранной роли.
        }



        private void BtnChangeRole_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Для изменения роли сначала выберите пользователя.",
                "Управление ролями",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }



        private void BtnBlockUser_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Для блокировки сначала выберите пользователя.",
                "Управление пользователями",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void StatisticButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Carts.StatisticAdminPage());
        }
    }
}