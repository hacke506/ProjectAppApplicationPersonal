using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ProjectApp.AuthPage
{
    public partial class ResetPasswordPage : Page
    {
        public ResetPasswordPage()
        {
            InitializeComponent();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }

        private void BtnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string email = TxtEmail.Text.Trim();
            string currentPassword = TxtCurrentPassword.Password;
            string password = TxtNewPassword.Password;
            string confirmPassword = TxtConfirmPassword.Password;

            if (login == "" || email == "" ||
                password == "" || confirmPassword == "" || currentPassword == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов!");
                return;
            }

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.FirstOrDefault(u =>
                        u.Login == login &&
                        u.Email == email &&
                        u.IsActive);

                    if (user == null || !PasswordHelper.VerifyPassword(currentPassword, user.PasswordHash))
                    {
                        MessageBox.Show("Проверьте данные и текущий пароль. Если он утерян, обратитесь к администратору.");
                        return;
                    }

                    user.PasswordHash =
                        PasswordHelper.HashPassword(password);

                    db.SaveChanges();

                    MessageBox.Show("Пароль успешно изменён!");

                    NavigationService?.Navigate(new LoginPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}