using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class HomePage : Page
    {
        private string currentRole = "";

        public HomePage()
        {
            InitializeComponent();
            Loaded += HomePage_Loaded;
        }


        private void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(new AuthPage.LoginPage());
                return;
            }

            LoadUserRole();
        }


        private void LoadUserRole()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    int userId = CurrentUser.User.UserID;

                    var user = db.Users.FirstOrDefault(
                        u => u.UserID == userId && u.IsActive);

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

                    ConfigureWelcome(user.Login);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки пользователя: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }




        private void ConfigureWelcome(string login)
        {
            TxtWelcome.Text = "Добро пожаловать, " + login + "!";
            TxtRole.Text = currentRole;

            if (currentRole == "Администратор")
            {
                TxtFeatures.Text =
                    "• Управление пользователями\n" +
                    "• Контроль вакансий и заявок\n" +
                    "• Управление сотрудниками и отделами\n" +
                    "• Контроль работы системы";
            }
            else if (currentRole == "HR-менеджер")
            {
                TxtFeatures.Text =
                    "• Управление вакансиями\n" +
                    "• Рассмотрение заявок\n" +
                    "• Планирование собеседований\n" +
                    "• Работа с кандидатами";
            }
            else if (currentRole == "Пользователь")
            {
                TxtFeatures.Text =
                    "• Просмотр открытых вакансий\n" +
                    "• Подача заявок на работу\n" +
                    "• Отслеживание своих заявок\n" +
                    "• Просмотр собеседований";
            }
            else
            {
                TxtFeatures.Text = "Добро пожаловать в ThunderRobot!";
            }
        }


        private bool HasRole(params string[] roles)
        {
            return CurrentUser.User != null &&
                   roles.Contains(currentRole);
        }


        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUserRole();
        }

        private void VacanciesButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("Пользователь", "HR-менеджер", "Администратор"))
                NavigationService.Navigate(new VacationPage());
        }

        private void CandidatesButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("HR-менеджер", "Администратор"))
                NavigationService.Navigate(new CandidatePage());
        }

        private void ApplicationsButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("Пользователь", "HR-менеджер", "Администратор"))
                NavigationService.Navigate(new ApplicationPage());
        }

        private void InterviewsButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("Пользователь", "HR-менеджер", "Администратор"))
                NavigationService.Navigate(new InterviewsPage());
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("HR-менеджер", "Администратор"))
                NavigationService.Navigate(new WorkerPage());
        }

        private void DepartmentsButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("HR-менеджер", "Администратор"))
                NavigationService.Navigate(new OtgelPage());
        }

        private void AboutCompanyButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AbouthCompanyPage());
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("Администратор"))
                NavigationService.Navigate(new AdminPanelPage());
        }

        private void ManagerButton_Click(object sender, RoutedEventArgs e)
        {
            if (HasRole("HR-менеджер"))
                NavigationService.Navigate(new ManagerPanelPage());
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User != null)
                NavigationService.Navigate(new ProfilePage());
        }


        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CurrentUser.Clear();

                NavigationService.Navigate(new AuthPage.LoginPage());

                while (NavigationService.CanGoBack)
                    NavigationService.RemoveBackEntry();
            }
        }
    }
}
