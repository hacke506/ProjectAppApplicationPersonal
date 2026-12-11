using ProjectApp.Pages;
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

namespace ProjectApp.AuthPage
{
    public partial class LoginPage : Page
    {
        private string captchaCode;

        private static readonly Random random = new Random();

        public LoginPage()
        {
            InitializeComponent();

            GenerateCaptcha();
        }

 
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


        private void BtnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
        }

        private void BtnGoToRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }


        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtLogin.Text))
            {
                MessageBox.Show("Введите логин!");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Введите пароль!");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtCaptchaInput.Text))
            {
                MessageBox.Show("Введите CAPTCHA!");
                return;
            }

            if (!string.Equals(
                TxtCaptchaInput.Text.Trim(),
                captchaCode,
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Неверная CAPTCHA!");

                GenerateCaptcha();

                return;
            }

            MessageBox.Show("CAPTCHA успешно пройдена!");


            NavigationService?.Navigate(new HomePage());
        }
    }

}
