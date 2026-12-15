using ProjectApp.Pages;
using ProjectApp.Helpers;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace ProjectApp.AuthPage
{
public partial class LoginPage : Page
{
private string captchaCode;

    private int failedAttempts = 0;

    private static readonly Random random = new Random();

    public LoginPage()
    {
        InitializeComponent();

        CaptchaPanel.Visibility = Visibility.Collapsed;
        TxtMessage.Visibility = Visibility.Collapsed;

        GenerateCaptcha();
    }

    // Генерация CAPTCHA

    private void GenerateCaptcha()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        char[] code = new char[4];

        for (int i = 0; i < code.Length; i++)
        {
            code[i] = chars[random.Next(chars.Length)];
        }

        captchaCode = new string(code);

        TxtCaptchaCanvas.Text = captchaCode;
        TxtCaptchaInput.Clear();
    }

    // Обновление CAPTCHA

    private void BtnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
    {
        GenerateCaptcha();
    }

    // Переход к регистрации

    private void BtnGoToRegister_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new RegisterPage());
    }

    // Проверка SHA256

    private bool VerifyPassword(string password, string storedHash)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha256.ComputeHash(bytes);

            string calculatedHash =
                BitConverter.ToString(hash)
                .Replace("-", "")
                .ToLowerInvariant();

            return string.Equals(
                calculatedHash,
                storedHash,
                StringComparison.OrdinalIgnoreCase);
        }
    }

    // Отображение сообщения

    private void ShowError(string message)
    {
        TxtMessage.Text = message;
        TxtMessage.Visibility = Visibility.Visible;
    }

    // Авторизация

    private void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        TxtMessage.Visibility = Visibility.Collapsed;

        string login = TxtLogin.Text.Trim();
        string password = TxtPassword.Password;

        if (string.IsNullOrWhiteSpace(login))
        {
            ShowError("Введите логин или почту.");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            ShowError("Введите пароль.");
            return;
        }

        // CAPTCHA обязательна после трех ошибок

        if (failedAttempts >= 3)
        {
            CaptchaPanel.Visibility = Visibility.Visible;

            if (string.IsNullOrWhiteSpace(TxtCaptchaInput.Text))
            {
                ShowError("Введите CAPTCHA.");
                return;
            }

            if (!string.Equals(
                TxtCaptchaInput.Text.Trim(),
                captchaCode,
                StringComparison.OrdinalIgnoreCase))
            {
                ShowError("Неверная CAPTCHA.");

                GenerateCaptcha();
                return;
            }
        }

        try
        {
            using (var db = new DatabaseApplicationPersonalEntities())
            {
                var user = db.Users.FirstOrDefault(
                    u => (u.Login == login || u.Email == login) && u.IsActive);

                if (user == null ||
                    string.IsNullOrEmpty(user.PasswordHash) ||
                    !(user.PasswordHash.StartsWith("PBKDF2$", StringComparison.Ordinal)
                      ? PasswordHelper.VerifyPassword(password, user.PasswordHash)
                      : VerifyPassword(password, user.PasswordHash)))
                {
                    failedAttempts++;

                    TxtPassword.Clear();

                    if (failedAttempts >= 3)
                    {
                        CaptchaPanel.Visibility = Visibility.Visible;
                        GenerateCaptcha();

                        ShowError(
                            "Неверный логин или пароль. " +
                            "Теперь требуется CAPTCHA.");
                    }
                    else
                    {
                        ShowError(
                            "Неверный логин или пароль. " +
                            "Попытка " + failedAttempts + " из 3.");
                    }

                    return;
                }

                // Успешная авторизация

                CurrentUser.User = user;

                failedAttempts = 0;

                MessageBox.Show(
                    "Вы успешно авторизовались!",
                    "ThunderRobot",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService?.Navigate(new HomePage());
            }
        }
        catch (Exception ex)
        {
            ShowError("Ошибка подключения к базе данных: " + ex.Message);
        }
    }
}

}
