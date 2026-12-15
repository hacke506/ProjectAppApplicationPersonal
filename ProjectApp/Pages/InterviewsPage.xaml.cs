using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class InterviewsPage : Page
    {
        private int currentUserId;
        private string currentRole = "";

        private List<InterviewView> interviews =
            new List<InterviewView>();

        public InterviewsPage()
        {
            InitializeComponent();
            Loaded += InterviewsPage_Loaded;
        }

        // Инициализация

        private void InterviewsPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(
                    new AuthPage.LoginPage());
                return;
            }

            currentUserId = CurrentUser.User.UserID;

            LoadUserRole();
        }

        // Определение роли

        private void LoadUserRole()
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

                        return;
                    }

                    var role = db.Roles.FirstOrDefault(
                        r => r.RoleID == user.RoleID);

                    if (role == null)
                        return;

                    currentRole = role.RoleName;

                    bool isAdmin =
                        currentRole == "Администратор";

                    bool isManager =
                        currentRole == "HR-менеджер";

                    BtnAdmin.Visibility = isAdmin
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                    BtnManager.Visibility = isManager
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                    BtnAddInterview.Visibility =
                        isAdmin || isManager
                        ? Visibility.Visible
                        : Visibility.Collapsed;
                }

                LoadInterviews();
            }
            catch
            {
                MessageBox.Show(
                    "Не удалось определить пользователя.");
            }
        }

        // Загрузка собеседований

        private void LoadInterviews()
        {
            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    var query =
                        from i in db.Interviews
                        join a in db.Applications
                            on i.ApplicationID equals a.ApplicationID
                        join c in db.Candidates
                            on a.CandidateID equals c.CandidateID
                        join v in db.Vacancies
                            on a.VacancyID equals v.VacancyID
                        where a.Status != "Ожидает записи" && a.Status != "Аннулирована"
                        select new InterviewView
                        {
                            InterviewID = i.InterviewID,
                            ApplicationID = i.ApplicationID,
                            InterviewerID = i.InterviewerID,

                            CandidateName =
                                c.FirstName + " " + c.LastName,

                            VacancyName = v.Position,

                            InterviewDate = i.InterviewDate,
                            InterviewType = i.InterviewType,
                            Location = i.Location,
                            Duration = i.Duration,
                            Status = i.Status,
                            Result = i.Result,
                            Comment = i.Comment
                        };

                    if (currentRole == "Пользователь")
                    {
                        query = query.Where(i =>
                            db.Applications.Any(a =>
                                a.ApplicationID == i.ApplicationID &&
                                db.Candidates.Any(c =>
                                    c.CandidateID == a.CandidateID &&
                                    c.UserID == currentUserId)));
                    }

                    interviews = query
                        .OrderByDescending(i => i.InterviewDate)
                        .ToList();
                }

                InterviewsDataGrid.ItemsSource = interviews;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки собеседований:\n" +
                    ex.Message);
            }
        }

        // Поиск

        private void TxtSearch_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (interviews == null)
                return;

            string search = TxtSearch.Text.Trim();

            InterviewsDataGrid.ItemsSource = interviews
                .Where(i =>
                    (i.CandidateName ?? "")
                    .IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||

                    (i.VacancyName ?? "")
                    .IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        // Обновление

        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadInterviews();
        }

        // Просмотр собеседования

        private void BtnViewInterview_Click(
            object sender, RoutedEventArgs e)
        {
            var selected =
                InterviewsDataGrid.SelectedItem as InterviewView;

            if (selected == null)
            {
                MessageBox.Show("Выберите собеседование.");
                return;
            }

            string result =
                string.IsNullOrWhiteSpace(selected.Result)
                ? "Не указан"
                : selected.Result;

            string comment =
                string.IsNullOrWhiteSpace(selected.Comment)
                ? "Нет комментария"
                : selected.Comment;

            MessageBox.Show(
                "Кандидат: " + selected.CandidateName +
                "\nВакансия: " + selected.VacancyName +
                "\nДата: " + selected.InterviewDate +
                "\nТип: " + selected.InterviewType +
                "\nМесто: " + selected.Location +
                "\nПродолжительность: " + selected.Duration +
                " мин.\nСтатус: " + selected.Status +
                "\nРезультат: " + result +
                "\nКомментарий: " + comment,
                "Информация о собеседовании",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Назначение собеседования

        private void BtnAddInterview_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole != "Администратор" &&
                currentRole != "HR-менеджер")
            {
                return;
            }

            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    var applications =
                        (from a in db.Applications
                         join c in db.Candidates
                            on a.CandidateID equals c.CandidateID
                         join v in db.Vacancies
                            on a.VacancyID equals v.VacancyID
                         where a.Status != "Отказ"
                         select new
                         {
                             a.ApplicationID,
                             Name = c.FirstName + " " +
                                    c.LastName + " — " +
                                    v.Position
                         }).ToList();

                    if (applications.Count == 0)
                    {
                        MessageBox.Show(
                            "Нет доступных заявок.");
                        return;
                    }

                    Window dialog = new Window
                    {
                        Title = "Назначение собеседования",
                        Width = 420,
                        Height = 510,
                        WindowStartupLocation =
                            WindowStartupLocation.CenterOwner,
                        Owner = Window.GetWindow(this),
                        ResizeMode = ResizeMode.NoResize,
                        Background = Brushes.White
                    };

                    StackPanel panel = new StackPanel
                    {
                        Margin = new Thickness(20)
                    };

                    TextBlock title = new TextBlock
                    {
                        Text = "Новое собеседование",
                        FontSize = 21,
                        FontWeight = FontWeights.SemiBold,
                        Margin = new Thickness(0, 0, 0, 15)
                    };

                    ComboBox comboApplication = new ComboBox
                    {
                        Height = 32,
                        ItemsSource = applications,
                        DisplayMemberPath = "Name",
                        SelectedValuePath = "ApplicationID",
                        SelectedIndex = 0
                    };

                    DatePicker datePicker = new DatePicker
                    {
                        SelectedDate = DateTime.Today.AddDays(1),
                        Height = 32
                    };

                    TextBox timeBox = new TextBox
                    {
                        Text = "10:00",
                        Height = 32,
                        Padding = new Thickness(5)
                    };

                    ComboBox typeBox = new ComboBox
                    {
                        Height = 32
                    };

                    typeBox.Items.Add("Очное");
                    typeBox.Items.Add("Онлайн");
                    typeBox.Items.Add("Телефонное");
                    typeBox.SelectedIndex = 0;

                    TextBox locationBox = new TextBox
                    {
                        Text = "Кабинет 103",
                        Height = 32,
                        Padding = new Thickness(5)
                    };

                    TextBox durationBox = new TextBox
                    {
                        Text = "30",
                        Height = 32,
                        Padding = new Thickness(5)
                    };

                    AddField(panel, "Заявка", comboApplication);
                    AddField(panel, "Дата", datePicker);
                    AddField(panel, "Время (чч:мм)", timeBox);
                    AddField(panel, "Тип", typeBox);
                    AddField(panel, "Место проведения", locationBox);
                    AddField(panel, "Продолжительность (мин.)",
                        durationBox);

                    Button saveButton = new Button
                    {
                        Content = "Назначить",
                        Height = 38,
                        Margin = new Thickness(0, 15, 0, 0),
                        Background = new SolidColorBrush(
                            Color.FromRgb(22, 131, 206)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0)
                    };

                    saveButton.Click += (s, args) =>
                    {
                        DateTime interviewDate;

                        int duration;

                        if (comboApplication.SelectedValue == null ||
                            datePicker.SelectedDate == null ||
                            !TimeSpan.TryParse(
                                timeBox.Text, out TimeSpan time) ||
                            !int.TryParse(
                                durationBox.Text, out duration) ||
                            duration <= 0 ||
                            duration > 480 ||
                            string.IsNullOrWhiteSpace(
                                locationBox.Text))
                        {
                            MessageBox.Show(
                                "Проверьте введённые данные.");
                            return;
                        }

                        interviewDate =
                            datePicker.SelectedDate.Value.Date.Add(time);

                        if (interviewDate <= DateTime.Now)
                        {
                            MessageBox.Show(
                                "Дата собеседования должна быть в будущем.");
                            return;
                        }

                        try
                        {
                            var interview = new Interviews
                            {
                                ApplicationID =
                                    (int)comboApplication.SelectedValue,

                                InterviewerID = currentUserId,
                                InterviewDate = interviewDate,
                                InterviewType =
                                    typeBox.SelectedItem.ToString(),
                                Location = locationBox.Text.Trim(),
                                Duration = duration,
                                Status = "Запланировано",
                                Result = null,
                                Comment =
                                    "Ожидается проведение собеседования.",
                                CreatedAt = DateTime.Now
                            };

                            db.Interviews.Add(interview);
                            db.SaveChanges();

                            MessageBox.Show(
                                "Собеседование успешно назначено!");

                            dialog.DialogResult = true;
                            dialog.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Ошибка сохранения:\n" + ex.Message);
                        }
                    };

                    panel.Children.Insert(0, title);
                    panel.Children.Add(saveButton);

                    dialog.Content = panel;

                    if (dialog.ShowDialog() == true)
                    {
                        LoadInterviews();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть форму:\n" + ex.Message);
            }
        }

        // Поля формы

        private void AddField(
            StackPanel panel,
            string title,
            Control control)
        {
            panel.Children.Add(new TextBlock
            {
                Text = title,
                Margin = new Thickness(0, 7, 0, 4),
                Foreground = Brushes.DimGray
            });

            panel.Children.Add(control);
        }

        // Модель отображения

        private class InterviewView
        {
            public int InterviewID { get; set; }

            public int ApplicationID { get; set; }

            public int InterviewerID { get; set; }

            public string CandidateName { get; set; }

            public string VacancyName { get; set; }

            public DateTime InterviewDate { get; set; }

            public string InterviewType { get; set; }

            public string Location { get; set; }

            public int Duration { get; set; }

            public string Status { get; set; }

            public string Result { get; set; }

            public string Comment { get; set; }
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
            LoadInterviews();
        }

        private void EmployeesButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new WorkerPage());
        }

        private void DepartmentsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OtgelPage());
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

        private void ExitButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CurrentUser.Clear();

                NavigationService.Navigate(
                    new AuthPage.LoginPage());

                while (NavigationService.CanGoBack)
                    NavigationService.RemoveBackEntry();
            }
        }
    }
}