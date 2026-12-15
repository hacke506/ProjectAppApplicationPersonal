using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ProjectApp.Helpers;
using FilePath = System.IO.Path;

namespace ProjectApp.Pages
{
    public partial class ProfilePage : Page
    {
        private static readonly string PhotoDirectory = FilePath.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ThunderRobot", "ProfilePhotos");

        private BitmapSource selectedPhoto;
        private int loadedUserId;

        public ProfilePage()
        {
            InitializeComponent();
            Loaded += ProfilePage_Loaded;
        }

        private void ProfilePage_Loaded(object sender, RoutedEventArgs e)
        {
            var session = CurrentUser.User;
            if (session == null)
            {
                NavigationService?.Navigate(new AuthPage.LoginPage());
                return;
            }

            if (loadedUserId == session.UserID)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.Single(u => u.UserID == session.UserID);
                    var profile = db.Candidates.FirstOrDefault(c => c.UserID == user.UserID);

                    TxtLogin.Text = user.Login;
                    TxtEmail.Text = user.Email;
                    TxtRole.Text = user.Roles?.RoleName ?? "Роль не определена";
                    TxtStatus.Text = user.IsActive ? "Активен" : "Неактивен";
                    TxtFirstName.Text = profile?.FirstName ?? "";
                    TxtLastName.Text = profile?.LastName ?? "";
                    TxtMiddleName.Text = profile?.MiddleName ?? "";
                    TxtPhone.Text = profile?.Phone ?? "";
                    TxtCity.Text = profile?.City ?? "";
                    TxtPostalCode.Text = profile?.PostalCode ?? "";
                    TxtExperience.Text = profile?.Experience?.ToString() ?? "";

                    selectedPhoto = null;
                    var photo = string.IsNullOrWhiteSpace(profile?.Photo) ? user.Photo : profile.Photo;
                    LoadSavedPhoto(photo);
                    loadedUserId = user.UserID;
                }
            }
            catch (Exception ex)
            {
                ProfileMessage.Text = "Не удалось открыть профиль: " + ex.GetBaseException().Message;
            }
        }

        private void SelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var picker = new OpenFileDialog
            {
                Title = "Выбор фотографии",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                CheckFileExists = true
            };
            if (picker.ShowDialog(Window.GetWindow(this)) != true)
                return;

            try
            {
                if (new FileInfo(picker.FileName).Length > 15 * 1024 * 1024)
                {
                    ProfileMessage.Text = "Выберите изображение размером до 15 МБ.";
                    return;
                }

                selectedPhoto = ReadPhoto(picker.FileName);
                ProfileImage.Source = selectedPhoto;
                ProfileMessage.Text = "Фото выбрано. Нажмите «Сохранить».";
            }
            catch (Exception)
            {
                ProfileMessage.Text = "Не удалось открыть изображение. Выберите JPG или PNG.";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var session = CurrentUser.User;
            if (session == null || session.UserID != loadedUserId)
                return;

            string firstName = TxtFirstName.Text.Trim();
            string email = TxtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(email))
            {
                ProfileMessage.Text = "Введите имя и электронную почту.";
                return;
            }

            int? experience = null;
            if (!string.IsNullOrWhiteSpace(TxtExperience.Text))
            {
                int years;
                if (!int.TryParse(TxtExperience.Text, out years) || years < 0)
                {
                    ProfileMessage.Text = "Опыт укажите целым неотрицательным числом.";
                    return;
                }

                experience = years;
            }

            string newPhotoFile = null;
            bool saved = false;
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.Single(u => u.UserID == session.UserID);
                    if (db.Users.Any(u => u.UserID != user.UserID && (u.Email == email || u.Login == email)))
                    {
                        ProfileMessage.Text = "Этот адрес уже используется другим пользователем.";
                        return;
                    }

                    var profile = db.Candidates.FirstOrDefault(c => c.UserID == user.UserID);
                    if (profile == null)
                    {
                        profile = new Candidates { UserID = user.UserID };
                        db.Candidates.Add(profile);
                    }

                    user.Email = email;
                    profile.FirstName = firstName;
                    profile.LastName = Optional(TxtLastName.Text);
                    profile.MiddleName = Optional(TxtMiddleName.Text);
                    profile.Phone = Optional(TxtPhone.Text);
                    profile.City = Optional(TxtCity.Text);
                    profile.PostalCode = Optional(TxtPostalCode.Text);
                    profile.Experience = experience;

                    if (selectedPhoto != null)
                    {
                        string fileName = Guid.NewGuid().ToString("N") + ".jpg";
                        Directory.CreateDirectory(PhotoDirectory);
                        newPhotoFile = FilePath.Combine(PhotoDirectory, fileName);
                        var encoder = new JpegBitmapEncoder { QualityLevel = 88 };
                        encoder.Frames.Add(BitmapFrame.Create(selectedPhoto));
                        using (var stream = File.Open(newPhotoFile, FileMode.CreateNew))
                            encoder.Save(stream);

                        user.Photo = fileName;
                        profile.Photo = fileName;
                    }

                    db.SaveChanges();
                    saved = true;
                    session.Email = user.Email;
                    session.Photo = user.Photo;
                    selectedPhoto = null;
                    ProfileMessage.Text = "Профиль сохранён.";
                }
            }
            catch (Exception ex)
            {
                if (!saved && newPhotoFile != null)
                {
                    try { File.Delete(newPhotoFile); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }

                ProfileMessage.Text = "Не удалось сохранить профиль: " + ex.GetBaseException().Message;
            }
        }

        private void LoadSavedPhoto(string photo)
        {
            ProfileImage.Source = null;
            if (string.IsNullOrWhiteSpace(photo))
                return;

            try
            {
                string file = FilePath.GetFileName(photo) == photo
                    ? FilePath.Combine(PhotoDirectory, photo)
                    : FilePath.IsPathRooted(photo)
                        ? photo
                        : FilePath.Combine(AppDomain.CurrentDomain.BaseDirectory, photo);

                if (File.Exists(file))
                    ProfileImage.Source = ReadPhoto(file);
            }
            catch (Exception)
            {
                ProfileMessage.Text = "Сохранённое фото не удалось открыть.";
            }
        }

        private static BitmapImage ReadPhoto(string file)
        {
            using (var stream = File.OpenRead(file))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.DecodePixelWidth = 640;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        private static string Optional(string value)
        {
            value = value.Trim();
            return value.Length == 0 ? null : value;
        }
    }
}
