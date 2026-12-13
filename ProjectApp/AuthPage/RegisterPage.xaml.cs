using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ProjectApp.AuthPage
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void BtnGoToAuth_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string firstName = TxtFirstName.Text.Trim();
            string lastName = TxtLastName.Text.Trim();
            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password;
            string confirmPassword = TxtConfirmPassword.Password;

            if (login == "" || firstName == "" || lastName == "" || email == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (login.Length < 4)
            {
                MessageBox.Show("Логин должен содержать минимум 4 символа!");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    using (var transaction = db.Database.BeginTransaction())
                    {
                    bool exists = db.Users.Any(u =>
                        u.Login == login || u.Email == email);

                    if (exists)
                    {
                        MessageBox.Show("Такой логин или Email уже существуют!");
                        return;
                    }

                    var role = db.Roles.FirstOrDefault(
                        r => r.RoleName == "Кандидат");

                    if (role == null)
                    {
                        MessageBox.Show("Роль кандидата не найдена!");
                        return;
                    }

                    var user = new Users
                    {
                        RoleID = role.RoleID,
                        Login = login,
                        Email = email,
                        PasswordHash = PasswordHelper.HashPassword(password),
                        IsActive = true
                    };

                    db.Users.Add(user);
                    db.SaveChanges();

                    var candidate = new Candidates
                    {
                        UserID = user.UserID,
                        FirstName = firstName,
                        LastName = lastName,
                        Experience = 0
                    };

                    db.Candidates.Add(candidate);
                    db.SaveChanges();
                    transaction.Commit();

                    MessageBox.Show(
                        "Регистрация успешно завершена!",
                        "ThunderRobot",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NavigationService.Navigate(new LoginPage());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message);
            }
        }
    }
}