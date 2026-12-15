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


        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadInterviews();
        }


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


        private void BtnAddInterview_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            var applications = ApplicationHelper.GetAllApplications()
                .Where(a => a.Status == "На рассмотрении")
                .ToList();
            if (applications.Count == 0)
            {
                MessageBox.Show("Нет заявок на рассмотрении.");
                return;
            }

            var applicationPicker = new ComboBox
            {
                MinHeight = 32,
                ItemsSource = applications.Select(a => new
                {
                    a.ApplicationID,
                    Label = $"{a.CandidateName} — {a.VacancyName}"
                }).ToList(),
                DisplayMemberPath = "Label",
                SelectedValuePath = "ApplicationID",
                SelectedIndex = 0
            };

            var next = new Button { Content = "Продолжить", IsDefault = true, Margin = new Thickness(0, 10, 0, 4), MinHeight = 30 };
            var cancel = new Button { Content = "Отмена", IsCancel = true, MinHeight = 30 };
            var fields = new StackPanel { Margin = new Thickness(16) };
            fields.Children.Add(new TextBlock { Text = "Выберите заявку", Margin = new Thickness(0, 0, 0, 8) });
            fields.Children.Add(applicationPicker);
            fields.Children.Add(next);
            fields.Children.Add(cancel);

            var dialog = new Window
            {
                Title = "Назначение собеседования",
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 420,
                SizeToContent = SizeToContent.Height,
                Content = fields
            };
            next.Click += (o, args) =>
            {
                if (applicationPicker.SelectedValue is int)
                    dialog.DialogResult = true;
            };

            if (dialog.ShowDialog() == true && applicationPicker.SelectedValue is int id)
            {
                var interview = new Carts.InterviewWorkflowWindow(id) { Owner = Window.GetWindow(this) };
                interview.ShowDialog();
                LoadInterviews();
            }
        }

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
            NavigationService.Navigate(new ApplicationPage());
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
