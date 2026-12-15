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
using System.IO;
using Microsoft.Win32;
using IOPath = System.IO.Path;

namespace ProjectApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private string _photoPath = null;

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

                if (user == null)
                {
                    MessageBox.Show("Профиль пользователя не найден.");
                    return;
                }

                // ===== Данные из таблицы Users =====
                TxtLogin.Text = user.Login;
                TxtEmail.Text = user.Email;

                // Загружаем роль пользователя
                var role = db.Roles.FirstOrDefault(r => r.RoleID == user.RoleID);
                if (role != null)
                {
                    TxtRole.Text = role.RoleName;
                }
                else
                {
                    TxtRole.Text = "Роль не определена";
                }

                // Статус активности
                TxtStatus.Text = user.IsActive ? "✓ Активен" : "✗ Неактивен";
                TxtStatus.Foreground = user.IsActive ? 
                    new SolidColorBrush(Color.FromRgb(39, 174, 96)) :  // Зелёный
                    new SolidColorBrush(Color.FromRgb(231, 64, 65));   // Красный

                // ===== Данные из таблицы Candidates =====
                if (candidate != null)
                {
                    TxtFirstName.Text = candidate.FirstName;
                    TxtLastName.Text = candidate.LastName;
                    TxtMiddleName.Text = candidate.MiddleName;
                    TxtPhone.Text = candidate.Phone ?? "";
                    TxtCity.Text = candidate.City ?? "";
                    TxtPostalCode.Text = candidate.PostalCode ?? "";
                    TxtExperience.Text = candidate.Experience?.ToString() ?? "";

                    // Загружаем фотографию, если она существует
                    _photoPath = candidate.Photo;
                    LoadProfilePhoto();
                }
                else
                {
                    TxtFirstName.Text = "";
                    TxtLastName.Text = "";
                    TxtMiddleName.Clear();
                    TxtPhone.Clear();
                    TxtCity.Clear();
                    TxtPostalCode.Clear();
                    TxtExperience.Text = "";
                }
            }
        }

        private void LoadProfilePhoto()
        {
            try
            {
                if (string.IsNullOrEmpty(_photoPath))
                {
                    // По умолчанию используем заглушку
                    ProfileImage.Source = null;
                    return;
                }

                // Пытаемся загрузить фотографию из пути
                if (File.Exists(_photoPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_photoPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ProfileImage.Source = bitmap;
                }
                else
                {
                    ProfileImage.Source = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке фотографии: " + ex.Message);
                ProfileImage.Source = null;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string firstName = TxtFirstName.Text.Trim();
            string lastName = TxtLastName.Text.Trim();
            string email = TxtEmail.Text.Trim();
            string phone = TxtPhone.Text.Trim();
            string experience = TxtExperience.Text.Trim();

            if (email == "" || (CurrentUser.IsCandidate && firstName == ""))
            {
                MessageBox.Show("Заполните обязательные поля профиля.");
                return;
            }

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.FirstOrDefault(u => u.UserID == CurrentUser.User.UserID);
                    var candidate = db.Candidates.FirstOrDefault(c => c.UserID == CurrentUser.User.UserID);

                    if (user == null)
                    {
                        MessageBox.Show("Профиль пользователя не найден.");
                        return;
                    }

                    // Проверяем, не используется ли Email другим пользователем
                    bool emailUsed = db.Users.Any(u => (u.Email == email || u.Login == email) && u.UserID != user.UserID);
                    if (emailUsed)
                    {
                        MessageBox.Show("Этот Email уже используется другим пользователем.");
                        return;
                    }

                    // ===== Сохраняем данные в Users =====
                    user.Email = email;


                    // ===== Сохраняем данные в Candidates =====
                    if (candidate != null)
                    {
                        candidate.FirstName = firstName;
                        candidate.LastName = string.IsNullOrWhiteSpace(lastName) ? null : lastName;
                        candidate.MiddleName = TxtMiddleName.Text.Trim();
                        candidate.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
                        candidate.City = TxtCity.Text.Trim();
                        candidate.PostalCode = TxtPostalCode.Text.Trim();

                        // Парсим опыт
                        if (int.TryParse(experience, out int exp) && exp >= 0)
                        {
                            candidate.Experience = exp;
                        }
                        else
                        {
                            candidate.Experience = null;
                        }


                    }

                    db.SaveChanges();
                    CurrentUser.User.Email = user.Email;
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
    }
}

