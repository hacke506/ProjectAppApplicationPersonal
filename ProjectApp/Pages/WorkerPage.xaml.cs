using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ProjectApp.Helpers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProjectApp.Pages
{
    public partial class WorkerPage : Page
    {
        public WorkerPage()
        {
            InitializeComponent();
            Loaded += (sender, args) => LoadWorkers();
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
            NavigationService.Navigate(new ApplicationPage());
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

        private List<WorkerRow> workers = new List<WorkerRow>();

        private bool CanManageWorkers => CurrentUser.IsAdmin || CurrentUser.IsManager;

        private void LoadWorkers()
        {
            if (!CanManageWorkers)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    DateTime today = DateTime.Today;
                    workers = db.Employees.OrderByDescending(e => e.HireDate).Select(e => new WorkerRow
                    {
                        EmployeeID = e.EmployeeID,
                        FirstName = e.Applications.Candidates.FirstName,
                        LastName = e.Applications.Candidates.LastName,
                        Phone = e.Applications.Candidates.Phone,
                        Position = e.Applications.Vacancies.Position,
                        DepartmentName = e.Applications.Vacancies.Departments.DepartmentName,
                        DepartmentID = e.Applications.Vacancies.DepartmentID,
                        HireDate = e.HireDate,
                        ContractNumber = e.ContractNumber,
                        Salary = e.Salary,
                        Status = e.HireDate <= today ? "Приступил к работе" : "Ожидает выхода"
                    }).ToList();

                    var departments = db.Departments.OrderBy(d => d.DepartmentName).Select(d => new DepartmentOption
                    {
                        ID = d.DepartmentID,
                        Name = d.DepartmentName
                    }).ToList();
                    TxtDepartments.Text = departments.Count.ToString();
                    departments.Insert(0, new DepartmentOption { Name = "Все отделы" });

                    int selected = ComboDepartment.SelectedValue is int id ? id : 0;
                    ComboDepartment.DisplayMemberPath = nameof(DepartmentOption.Name);
                    ComboDepartment.SelectedValuePath = nameof(DepartmentOption.ID);
                    ComboDepartment.ItemsSource = departments;
                    ComboDepartment.SelectedValue = departments.Any(d => d.ID == selected) ? selected : 0;

                    TxtTotalWorkers.Text = workers.Count.ToString();
                    TxtActiveWorkers.Text = workers.Count(w => w.HireDate <= today).ToString();
                    ApplyWorkerFilter();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить сотрудников: " + ex.GetBaseException().Message);
            }
        }

        private void ApplyWorkerFilter()
        {
            if (WorkersDataGrid == null || ComboDepartment == null || TxtSearch == null)
                return;

            string search = TxtSearch.Text.Trim();
            int department = ComboDepartment.SelectedValue is int id ? id : 0;
            WorkersDataGrid.ItemsSource = workers.Where(w =>
                (department == 0 || w.DepartmentID == department) &&
                (string.Join(" ", w.FirstName, w.LastName, w.Position, w.Phone)
                    .IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyWorkerFilter();
        private void RefreshButton_Click(object sender, RoutedEventArgs e) => LoadWorkers();
        private void ComboDepartment_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyWorkerFilter();

        private void BtnViewWorker_Click(object sender, RoutedEventArgs e)
        {
            var worker = WorkersDataGrid.SelectedItem as WorkerRow;
            if (worker == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            MessageBox.Show($"{worker.FirstName} {worker.LastName}\n{worker.Position}, {worker.DepartmentName}\n" +
                $"Дата выхода: {worker.HireDate:dd.MM.yyyy}\nДоговор: {worker.ContractNumber}\nОклад: {worker.Salary:N2}",
                "Сотрудник");
        }

        private void BtnEditWorker_Click(object sender, RoutedEventArgs e)
        {
            if (!CanManageWorkers)
                return;

            var worker = WorkersDataGrid.SelectedItem as WorkerRow;
            if (worker == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            var date = new DatePicker { SelectedDate = worker.HireDate };
            var contract = new TextBox { Text = worker.ContractNumber, MaxLength = 50 };
            var salary = new TextBox { Text = worker.Salary.ToString() };
            var save = new Button { Content = "Сохранить", IsDefault = true, MinHeight = 30, Margin = new Thickness(0, 10, 0, 0) };
            var cancel = new Button { Content = "Отмена", IsCancel = true, MinHeight = 30, Margin = new Thickness(0, 5, 0, 0) };
            var fields = new StackPanel { Margin = new Thickness(16) };
            fields.Children.Add(new TextBlock { Text = "Дата выхода" });
            fields.Children.Add(date);
            fields.Children.Add(new TextBlock { Text = "Номер договора" });
            fields.Children.Add(contract);
            fields.Children.Add(new TextBlock { Text = "Оклад" });
            fields.Children.Add(salary);
            fields.Children.Add(save);
            fields.Children.Add(cancel);

            var dialog = new Window
            {
                Title = "Редактирование сотрудника",
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 350,
                SizeToContent = SizeToContent.Height,
                Content = fields
            };

            save.Click += (o, args) =>
            {
                if (!date.SelectedDate.HasValue || string.IsNullOrWhiteSpace(contract.Text) ||
                    !decimal.TryParse(salary.Text, out decimal amount) || amount < 0 || amount > 99999999.99m)
                {
                    MessageBox.Show(dialog, "Укажите дату, номер договора и корректный оклад.");
                    return;
                }

                try
                {
                    using (var db = new DatabaseApplicationPersonalEntities())
                    {
                        var employee = db.Employees.Single(row => row.EmployeeID == worker.EmployeeID);
                        employee.HireDate = date.SelectedDate.Value.Date;
                        employee.ContractNumber = contract.Text.Trim();
                        employee.Salary = amount;
                        db.SaveChanges();
                    }
                    dialog.DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(dialog, "Не удалось сохранить сотрудника: " + ex.GetBaseException().Message);
                }
            };

            if (dialog.ShowDialog() == true)
                LoadWorkers();
        }

        private void BtnAddWorker_Click(object sender, RoutedEventArgs e)
        {
            if (!CanManageWorkers)
                return;

            SectionNavigation.ShowCard(this, new Carts.JobApplicationPage(), "Оформление сотрудника");
            LoadWorkers();
        }

        private sealed class DepartmentOption
        {
            public int ID { get; set; }
            public string Name { get; set; }
        }

        private sealed class WorkerRow
        {
            public int EmployeeID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string Position { get; set; }
            public string DepartmentName { get; set; }
            public int DepartmentID { get; set; }
            public DateTime HireDate { get; set; }
            public string ContractNumber { get; set; }
            public decimal Salary { get; set; }
            public string Status { get; set; }
        }
    }
}
