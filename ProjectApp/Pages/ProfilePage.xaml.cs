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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            Loaded += ProfilePage_Loaded;
        }

        private void ProfilePage_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(new AuthPage.LoginPage());
                return;
            }

            using (var db = new DatabaseApplicationPersonalEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.UserID == CurrentUser.User.UserID);
                var candidate = db.Candidates.FirstOrDefault(c => c.UserID == CurrentUser.User.UserID);

                if (user == null || candidate == null)
                {
                    MessageBox.Show("Профиль пользователя не найден.");
                    return;
                }

                TxtFirstName.Text = candidate.FirstName;
                TxtLastName.Text = candidate.LastName;
                TxtLogin.Text = user.Login;
                TxtEmail.Text = user.Email;
                TxtPhone.Text = candidate.Phone;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string firstName = TxtFirstName.Text.Trim();
            string lastName = TxtLastName.Text.Trim();
            string email = TxtEmail.Text.Trim();
            string phone = TxtPhone.Text.Trim();

            if (firstName == "" || lastName == "" || email == "")
            {
                MessageBox.Show("Заполните имя, фамилию и Email.");
                return;
            }

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.FirstOrDefault(u => u.UserID == CurrentUser.User.UserID);
                    var candidate = db.Candidates.FirstOrDefault(c => c.UserID == CurrentUser.User.UserID);

                    if (user == null || candidate == null)
                    {
                        MessageBox.Show("Профиль пользователя не найден.");
                        return;
                    }

                    bool emailUsed = db.Users.Any(u => u.Email == email && u.UserID != user.UserID);
                    if (emailUsed)
                    {
                        MessageBox.Show("Этот Email уже используется другим пользователем.");
                        return;
                    }

                    candidate.FirstName = firstName;
                    candidate.LastName = lastName;
                    candidate.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
                    user.Email = email;
                    db.SaveChanges();

                    MessageBox.Show("Профиль сохранён.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения профиля: " + ex.Message);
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
    }
}
