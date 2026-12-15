using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class VacationPage : Page
    {
        private List<VacancyView> vacancies =
        new List<VacancyView>();

        private int currentUserId;
        private int selectedVacancyId;

        private string currentRole = "";

        private bool isCandidate;

        public VacationPage()
        {
            InitializeComponent();
            Loaded += VacationPage_Loaded;
        }


        private void VacationPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                NavigationService.Navigate(
                    new AuthPage.LoginPage());

                return;
            }

            currentUserId = CurrentUser.User.UserID;

            if (ConfigureMenu())
            {
                LoadVacancies();
            }
        }


        private bool ConfigureMenu()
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

                        return false;
                    }

                    var role = db.Roles.FirstOrDefault(
                        r => r.RoleID == user.RoleID);

                    if (role == null)
                    {
                        MessageBox.Show("Роль пользователя не найдена.");
                        return false;
                    }

                    currentRole = role.RoleName;


                    isCandidate = user.RoleID == 3;
                    StaffVacancyActions.Visibility = user.RoleID == 1 || user.RoleID == 2
                        ? Visibility.Visible : Visibility.Collapsed;






                    BtnApply.Visibility = isCandidate
                        ? Visibility.Visible : Visibility.Collapsed;

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка определения роли: " + ex.Message);

                return false;
            }
        }


        private void LoadVacancies()
        {
            try
            {
                using (var db =
                    new DatabaseApplicationPersonalEntities())
                {
                    bool isStaff = CurrentUser.IsAdmin || CurrentUser.IsManager;
                    vacancies =
                        (from v in db.Vacancies
                         join d in db.Departments
                         on v.DepartmentID equals d.DepartmentID
                         where isStaff || v.Status == "Открыта"
                         select new VacancyView
                         {
                             VacancyID = v.VacancyID,
                             Position = v.Position,
                             Requirements = v.Requirements,
                             DepartmentName = d.DepartmentName,
                             Salary = v.Salary,
                             OpenDate = v.OpenDate,
                             Status = v.Status
                         }).ToList();
                }

                var previous = DepartmentFilter.SelectedItem as string;
                var names = vacancies.Select(v => v.DepartmentName).Distinct().OrderBy(n => n).ToList();
                names.Insert(0, "Все отделы");
                DepartmentFilter.ItemsSource = names;
                DepartmentFilter.SelectedIndex = Math.Max(0, names.IndexOf(previous));

                selectedVacancyId = 0;

                ApplyFilter();

                BtnApply.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить вакансии: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void TxtSearch_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (VacanciesDataGrid == null || DepartmentFilter == null)
                return;
            string search = TxtSearch.Text.Trim();

            var result = vacancies.Where(v =>
                (DepartmentFilter.SelectedIndex <= 0 || v.DepartmentName == (string)DepartmentFilter.SelectedItem) &&
                !string.IsNullOrEmpty(v.Position) &&
                v.Position.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            VacanciesDataGrid.ItemsSource = result;
            TxtSelectedVacancy.Text = result.Count == 0 ? "Вакансии не найдены." : "Выберите вакансию из списка";
        }


        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();

            LoadVacancies();
        }


        private void VacanciesDataGrid_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            var selected =
                VacanciesDataGrid.SelectedItem as VacancyView;

            if (selected == null)
            {
                selectedVacancyId = 0;
                BtnApply.IsEnabled = false;
                return;
            }

            selectedVacancyId = selected.VacancyID;

            TxtSelectedVacancy.Text =
                selected.Position + "\nТребования: " + (selected.Requirements ?? "не указаны");

            BtnApply.IsEnabled = isCandidate;
        }


        private void BtnApply_Click(
            object sender, RoutedEventArgs e)
        {
            if (!isCandidate || selectedVacancyId == 0)
                return;

            if (ProjectApp.Helpers.CurrentUser.IsCandidate)
                NavigationService.Navigate(new ApplicationPage(selectedVacancyId));
        }


        private void AddVacancy_Click(object sender, RoutedEventArgs e)
        {
            EditVacancy(null);
        }

        private void EditVacancy_Click(object sender, RoutedEventArgs e)
        {
            if (selectedVacancyId == 0)
            {
                MessageBox.Show("Выберите вакансию.");
                return;
            }

            EditVacancy(selectedVacancyId);
        }

        private void EditVacancy(int? vacancyId)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var vacancy = vacancyId.HasValue
                        ? db.Vacancies.Find(vacancyId.Value)
                        : new Vacancies { Status = "Открыта", OpenDate = DateTime.Today };
                    if (vacancy == null)
                    {
                        MessageBox.Show("Вакансия уже удалена.");
                        LoadVacancies();
                        return;
                    }

                    var position = new TextBox { Text = vacancy.Position, MaxLength = 100 };
                    var departments = new ComboBox
                    {
                        ItemsSource = db.Departments.OrderBy(d => d.DepartmentName).ToList(),
                        DisplayMemberPath = "DepartmentName",
                        SelectedValuePath = "DepartmentID"
                    };
                    if (vacancy.DepartmentID > 0)
                        departments.SelectedValue = vacancy.DepartmentID;
                    else
                        departments.SelectedIndex = 0;

                    var requirements = new TextBox
                    {
                        Text = vacancy.Requirements,
                        MaxLength = 500,
                        MinHeight = 62,
                        AcceptsReturn = true,
                        TextWrapping = TextWrapping.Wrap,
                        VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                    };
                    var salary = new TextBox { Text = vacancy.Salary?.ToString() ?? "" };
                    var status = new ComboBox { ItemsSource = new[] { "Открыта", "Закрыта" } };
                    status.SelectedItem = vacancy.Status;
                    var save = new Button { Content = "Сохранить", IsDefault = true, MinHeight = 30 };
                    var close = new Button { Content = "Отмена", IsCancel = true, MinHeight = 30, Margin = new Thickness(0, 6, 0, 0) };

                    var fields = new StackPanel { Margin = new Thickness(16) };
                    AddVacancyField(fields, "Должность", position);
                    AddVacancyField(fields, "Отдел", departments);
                    AddVacancyField(fields, "Требования", requirements);
                    AddVacancyField(fields, "Оклад", salary);
                    AddVacancyField(fields, "Статус", status);
                    fields.Children.Add(save);
                    fields.Children.Add(close);

                    var dialog = new Window
                    {
                        Title = vacancyId.HasValue ? "Редактирование вакансии" : "Новая вакансия",
                        Owner = Window.GetWindow(this),
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Width = 420,
                        Height = 455,
                        MinHeight = 350,
                        Content = new ScrollViewer { Content = fields, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
                    };
                    save.Click += (o, args) =>
                    {
                        if (string.IsNullOrWhiteSpace(position.Text) || !(departments.SelectedValue is int departmentId) ||
                            !(status.SelectedItem is string selectedStatus))
                        {
                            MessageBox.Show(dialog, "Укажите должность, отдел и статус.");
                            return;
                        }

                        decimal? amount = null;
                        if (!string.IsNullOrWhiteSpace(salary.Text))
                        {
                            if (!decimal.TryParse(salary.Text, out decimal value) || value < 0 || value > 99999999.99m)
                            {
                                MessageBox.Show(dialog, "Укажите корректный оклад или оставьте поле пустым.");
                                return;
                            }
                            amount = value;
                        }

                        try
                        {
                            if (!db.Departments.Any(d => d.DepartmentID == departmentId))
                                throw new InvalidOperationException("Выбранный отдел больше недоступен.");

                            vacancy.Position = position.Text.Trim();
                            vacancy.DepartmentID = departmentId;
                            vacancy.Requirements = string.IsNullOrWhiteSpace(requirements.Text) ? null : requirements.Text.Trim();
                            vacancy.Salary = amount;
                            vacancy.Status = selectedStatus;
                            if (!vacancyId.HasValue && db.Entry(vacancy).State == System.Data.Entity.EntityState.Detached)
                            {
                                vacancy.CreatedBy = CurrentUser.User.UserID;
                                db.Vacancies.Add(vacancy);
                            }
                            db.SaveChanges();
                            dialog.DialogResult = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(dialog, "Не удалось сохранить вакансию: " + ex.GetBaseException().Message);
                        }
                    };

                    if (dialog.ShowDialog() == true)
                        LoadVacancies();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть вакансию: " + ex.GetBaseException().Message);
            }
        }

        private static void AddVacancyField(StackPanel panel, string label, Control field)
        {
            panel.Children.Add(new TextBlock { Text = label });
            field.MinHeight = Math.Max(30, field.MinHeight);
            field.Margin = new Thickness(0, 3, 0, 8);
            panel.Children.Add(field);
        }

        private class VacancyView
        {
            public string Requirements { get; set; }
            public int VacancyID { get; set; }

            public string Position { get; set; }

            public string DepartmentName { get; set; }

            public decimal? Salary { get; set; }

            public DateTime OpenDate { get; set; }

            public string Status { get; set; }
        }


        private void HomeButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void VacanciesButton_Click(
            object sender, RoutedEventArgs e)
        {
            LoadVacancies();
        }

        private void CandidatesButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор" ||
                currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new CandidatePage());
            }
        }

        private void ApplicationsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ApplicationPage());
        }

        private void InterviewsButton_Click(
            object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterviewsPage());
        }

        private void EmployeesButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор" ||
                currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new WorkerPage());
            }
        }

        private void DepartmentsButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор" ||
                currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new OtgelPage());
            }
        }

        private void AdminButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "Администратор")
            {
                NavigationService.Navigate(new AdminPanelPage());
            }
        }

        private void ManagerButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (currentRole == "HR-менеджер")
            {
                NavigationService.Navigate(new ManagerPanelPage());
            }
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
                "Выйти из аккаунта?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CurrentUser.Clear();

                NavigationService.Navigate(
                    new AuthPage.LoginPage());

                while (NavigationService.CanGoBack)
                {
                    NavigationService.RemoveBackEntry();
                }
            }
        }
    }

}
