using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class VacationPage : Page
    {
        private List<VacancyView> vacancies =
        new List<VacancyView>();

        private int currentUserId;
        private int selectedVacancyId;

        private string currentRole = "";

        private bool isCandidate;

        public VacationPage()
        {
            InitializeComponent();
            Loaded += VacationPage_Loaded;
        }

        // Загрузка страницы

        private void VacationPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(
                    new AuthPage.LoginPage());

                return;
            }

            currentUserId = CurrentUser.User.UserID;

            if (ConfigureMenu())
            {
                LoadVacancies();
            }
        }

        // Настройка меню по ролям

        private bool ConfigureMenu()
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

                        return false;
                    }

                    var role = db.Roles.FirstOrDefault(
                        r => r.RoleID == user.RoleID);

                    if (role == null)
                    {
                        MessageBox.Show("Роль пользователя не найдена.");
                        return false;
                    }

                    currentRole = role.RoleName;

                    bool admin = currentRole == "Администратор";
                    bool manager = currentRole == "HR-менеджер";

                    bool staff = admin || manager;

                    isCandidate = currentRole == "Кандидат";

                    BtnCandidates.Visibility = staff
                        ? Visibility.Visible : Visibility.Collapsed;

                    BtnEmployees.Visibility = staff
                        ? Visibility.Visible : Visibility.Collapsed;

                    BtnDepartments.Visibility = staff
                        ? Visibility.Visible : Visibility.Collapsed;

                    BtnAdmin.Visibility = admin
                        ? Visibility.Visible : Visibility.Collapsed;

                    BtnManager.Visibility = manager
                        ? Visibility.Visible : Visibility.Collapsed;

                    BtnApply.Visibility = isCandidate
                        ? Visibility.Visible : Visibility.Collapsed;

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка определения роли: " + ex.Message);

                return false;
            }
        }

        // Загрузка вакансий из SQL Server

        private void LoadVacancies()
        {
            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    vacancies =
                        (from v in db.Vacancies
                         join d in db.Departments
                         on v.DepartmentID equals d.DepartmentID
                         where v.Status == "Открыта"
                         select new VacancyView
                         {
                             VacancyID = v.VacancyID,
                             Position = v.Position,
                             DepartmentName = d.DepartmentName,
                             Salary = v.Salary,
                             OpenDate = v.OpenDate,
                             Status = v.Status
                         }).ToList();
                }

                VacanciesDataGrid.ItemsSource = vacancies;

                selectedVacancyId = 0;

                TxtSelectedVacancy.Text =
                    "Выберите вакансию из списка";

                BtnApply.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить вакансии: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Поиск вакансий

        private void TxtSearch_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            string search = TxtSearch.Text.Trim();

            var result = vacancies.Where(v =>
                !string.IsNullOrEmpty(v.Position) &&
                v.Position.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            VacanciesDataGrid.ItemsSource = result;
        }

        // Обновление списка

        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();

            LoadVacancies();
        }

        // Выбор вакансии

        private void VacanciesDataGrid_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            var selected =
                VacanciesDataGrid.SelectedItem as VacancyView;

            if (selected == null)
            {
                selectedVacancyId = 0;
                BtnApply.IsEnabled = false;
                return;
            }

            selectedVacancyId = selected.VacancyID;

            TxtSelectedVacancy.Text =
                "Выбрана вакансия: " + selected.Position;

            BtnApply.IsEnabled = isCandidate;
        }

        // Подача заявки

        private void BtnApply_Click(
            object sender, RoutedEventArgs e)
        {
            if (!isCandidate || selectedVacancyId == 0)
                return;

            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    var candidate = db.Candidates.FirstOrDefault(
                        c => c.UserID == currentUserId);

                    if (candidate == null)
                    {
                        MessageBox.Show(
                            "Сначала заполните профиль кандидата.");

                        return;
                    }

                    bool alreadyApplied = db.Applications.Any(
                        a => a.CandidateID == candidate.CandidateID &&
                             a.VacancyID == selectedVacancyId);

                    if (alreadyApplied)
                    {
                        MessageBox.Show(
                            "Вы уже подавали заявку на эту вакансию.");

                        return;
                    }

                    var vacancy = db.Vacancies.FirstOrDefault(
                        v => v.VacancyID == selectedVacancyId &&
                             v.Status == "Открыта");

                    if (vacancy == null)
                    {
                        MessageBox.Show(
                            "Эта вакансия больше недоступна.");

                        LoadVacancies();
                        return;
                    }

                    var application = new Applications
                    {
                        CandidateID = candidate.CandidateID,
                        VacancyID = selectedVacancyId,
                        ApplicationDate = DateTime.Today,
                        Status = "На рассмотрении"
                    };

                    db.Applications.Add(application);

                    db.SaveChanges();

                    MessageBox.Show(
                        "Заявка успешно отправлена!",
                        "Готово",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    BtnApply.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось отправить заявку: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Модель отображения вакансии

        private class VacancyView
        {
            public int VacancyID { get; set; }

            public string Position { get; set; }

            public string DepartmentName { get; set; }

            public decimal? Salary { get; set; }

            public DateTime OpenDate { get; set; }

            public string Status { get; set; }
        }

        // Навигация

        private void HomeButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void VacanciesButton_Click(
            object sender, RoutedEventArgs e)
        {
            LoadVacancies();
        }

        private void CandidatesButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор" ||
                currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new CandidatePage());
            }
        }

        private void ApplicationsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ApplicationPage());
        }

        private void InterviewsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterviewsPage());
        }

        private void EmployeesButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор" ||
                currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new WorkerPage());
            }
        }

        private void DepartmentsButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор" ||
                currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new OtgelPage());
            }
        }

        private void AdminButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор")
            {
                NavigationService.Navigate(new AdminPanelPage());
            }
        }

        private void ManagerButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new ManagerPanelPage());
            }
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
                "Выйти из аккаунта?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CurrentUser.Clear();

                NavigationService.Navigate(
                    new AuthPage.LoginPage());

                while (NavigationService.CanGoBack)
                {
                    NavigationService.RemoveBackEntry();
                }
            }
        }
    }

}