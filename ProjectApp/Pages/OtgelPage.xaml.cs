using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class OtgelPage : Page
    {
        private List<DepartmentView> departments =
            new List<DepartmentView>();

        private string currentRole = "";

        private bool isAuthorized;

        public OtgelPage()
        {
            InitializeComponent();
            Loaded += OtgelPage_Loaded;
        }

        // Загрузка страницы

        private void OtgelPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(
                    new AuthPage.LoginPage());
                return;
            }

            if (ConfigureMenu())
                LoadDepartments();
        }

        // Проверка роли

        private bool ConfigureMenu()
        {
            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    int userId = CurrentUser.User.UserID;

                    var user = db.Users.FirstOrDefault(
                        u => u.UserID == userId && u.IsActive);

                    if (user == null)
                        return false;

                    var role = db.Roles.FirstOrDefault(
                        r => r.RoleID == user.RoleID);

                    if (role == null)
                        return false;

                    currentRole = role.RoleName;

                    bool admin = currentRole == "Администратор";
                    bool manager = currentRole == "HR-менеджер";

                    isAuthorized = admin || manager;

                    BtnAdmin.Visibility = admin
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                    BtnManager.Visibility = manager
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                    if (!isAuthorized)
                    {
                        MessageBox.Show(
                            "У вас нет доступа к управлению отделами.");

                        NavigationService.Navigate(new HomePage());

                        return false;
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка проверки доступа: " + ex.Message);

                return false;
            }
        }

        // Загрузка отделов

        private void LoadDepartments()
        {
            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    departments = db.Departments
                        .Select(d => new DepartmentView
                        {
                            DepartmentID = d.DepartmentID,
                            DepartmentName = d.DepartmentName,
                            VacancyCount = db.Vacancies.Count(
                                v => v.DepartmentID == d.DepartmentID)
                        })
                        .ToList();
                }

                DepartmentsDataGrid.ItemsSource = departments;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки отделов: " + ex.Message);
            }
        }

        // Поиск

        private void TxtSearch_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            string search = TxtSearch.Text.Trim();

            DepartmentsDataGrid.ItemsSource = departments
                .Where(d =>
                    d.DepartmentName != null &&
                    d.DepartmentName.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        // Обновление

        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadDepartments();
        }

        // Выбор отдела

        private DepartmentView GetSelectedDepartment()
        {
            return DepartmentsDataGrid.SelectedItem as DepartmentView;
        }

        // Добавление отдела

        private void BtnAddDepartment_Click(
            object sender, RoutedEventArgs e)
        {
            if (!isAuthorized)
                return;

            string name = ShowDepartmentDialog(
                "Добавление отдела",
                "Введите название нового отдела:");

            if (string.IsNullOrWhiteSpace(name))
                return;

            name = name.Trim();

            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    bool exists = db.Departments.Any(
                        d => d.DepartmentName == name);

                    if (exists)
                    {
                        MessageBox.Show(
                            "Такой отдел уже существует.");
                        return;
                    }

                    var department = new Departments
                    {
                        DepartmentName = name
                    };

                    db.Departments.Add(department);
                    db.SaveChanges();
                }

                LoadDepartments();

                MessageBox.Show("Отдел успешно добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка добавления отдела: " + ex.Message);
            }
        }

        // Редактирование отдела

        private void BtnEditDepartment_Click(
            object sender, RoutedEventArgs e)
        {
            if (!isAuthorized)
                return;

            var selected = GetSelectedDepartment();

            if (selected == null)
            {
                MessageBox.Show("Выберите отдел.");
                return;
            }

            string name = ShowDepartmentDialog(
                "Редактирование отдела",
                "Введите новое название отдела:",
                selected.DepartmentName);

            if (string.IsNullOrWhiteSpace(name))
                return;

            name = name.Trim();

            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    bool exists = db.Departments.Any(
                        d => d.DepartmentName == name &&
                             d.DepartmentID != selected.DepartmentID);

                    if (exists)
                    {
                        MessageBox.Show(
                            "Отдел с таким названием уже существует.");
                        return;
                    }

                    var department = db.Departments.FirstOrDefault(
                        d => d.DepartmentID == selected.DepartmentID);

                    if (department == null)
                    {
                        MessageBox.Show("Отдел не найден.");
                        return;
                    }

                    department.DepartmentName = name;

                    db.SaveChanges();
                }

                LoadDepartments();

                MessageBox.Show("Изменения сохранены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка редактирования: " + ex.Message);
            }
        }

        // Просмотр отдела

        private void BtnViewDepartment_Click(
            object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedDepartment();

            if (selected == null)
            {
                MessageBox.Show("Выберите отдел.");
                return;
            }

            MessageBox.Show(
                "Информация об отделе\n\n" +
                "ID: " + selected.DepartmentID + "\n" +
                "Название: " + selected.DepartmentName + "\n" +
                "Количество вакансий: " + selected.VacancyCount,
                "ThunderRobot",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Диалог ввода названия

        private string ShowDepartmentDialog(
            string title,
            string message,
            string initialValue = "")
        {
            Window dialog = new Window
            {
                Title = title,
                Width = 390,
                Height = 190,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                Owner = Window.GetWindow(this),
                Background = System.Windows.Media.Brushes.White
            };

            Grid grid = new Grid
            {
                Margin = new Thickness(20)
            };

            grid.RowDefinitions.Add(
                new RowDefinition { Height = new GridLength(35) });

            grid.RowDefinitions.Add(
                new RowDefinition { Height = new GridLength(40) });

            grid.RowDefinitions.Add(
                new RowDefinition { Height = new GridLength(50) });

            TextBlock label = new TextBlock
            {
                Text = message,
                VerticalAlignment = VerticalAlignment.Center
            };

            TextBox input = new TextBox
            {
                Text = initialValue,
                Height = 30,
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 4)
            };

            StackPanel buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };

            Button save = new Button
            {
                Content = "Сохранить",
                Width = 100,
                Height = 32,
                Margin = new Thickness(4),
                IsDefault = true,
                Background =
                    new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(22, 131, 206)),
                Foreground = System.Windows.Media.Brushes.White
            };

            Button cancel = new Button
            {
                Content = "Отмена",
                Width = 85,
                Height = 32,
                Margin = new Thickness(4),
                IsCancel = true
            };

            save.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(input.Text))
                {
                    MessageBox.Show("Введите название отдела.");
                    return;
                }

                dialog.DialogResult = true;
            };

            buttons.Children.Add(save);
            buttons.Children.Add(cancel);

            Grid.SetRow(label, 0);
            Grid.SetRow(input, 1);
            Grid.SetRow(buttons, 2);

            grid.Children.Add(label);
            grid.Children.Add(input);
            grid.Children.Add(buttons);

            dialog.Content = grid;

            return dialog.ShowDialog() == true
                ? input.Text
                : null;
        }

        // Модель отображения

        private class DepartmentView
        {
            public int DepartmentID { get; set; }

            public string DepartmentName { get; set; }

            public int VacancyCount { get; set; }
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
            NavigationService.Navigate(new VacationPage());
        }

        private void CandidatesButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CandidatePage());
        }

        private void ApplicationsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(
                (ProjectApp.Helpers.CurrentUser.IsAdmin || ProjectApp.Helpers.CurrentUser.IsManager)
                    ? (Page)new Carts.JobApplicationPage()
                    : new ApplicationPage());
        }

        private void InterviewsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterviewsPage());
        }

        private void EmployeesButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new WorkerPage());
        }

        private void DepartmentsButton_Click(
            object sender, RoutedEventArgs e)
        {
            LoadDepartments();
        }

        private void AdminButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор")
                NavigationService.Navigate(new AdminPanelPage());
        }

        private void ManagerButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "HR-менеджер")
                NavigationService.Navigate(new ManagerPanelPage());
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
                MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            CurrentUser.Clear();

            NavigationService.Navigate(
                new AuthPage.LoginPage());

            while (NavigationService.CanGoBack)
                NavigationService.RemoveBackEntry();
        }
    }
}