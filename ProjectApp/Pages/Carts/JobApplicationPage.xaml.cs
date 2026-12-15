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
using ProjectApp.Helpers;

namespace ProjectApp.Pages.Carts
{
    /// <summary>
    /// Логика взаимодействия для JobApplicationPage.xaml
    /// </summary>
    public partial class JobApplicationPage : Page
    {
        private List<ApplicationViewModel> allApplications = new List<ApplicationViewModel>();
        private ApplicationViewModel selectedHireApplication;
        public List<string> StatusOptions { get; } = new List<string>
        {
            "На рассмотрении", "Принят", "Отказано", "Собеседование"
        };

        private readonly int? initialVacancyId;
        internal Window ApplicationHost { get; set; }

        public JobApplicationPage(int? initialVacancyId = null)
        {
            this.initialVacancyId = initialVacancyId;
            InitializeComponent();
            DataContext = this;
            Loaded += JobApplicationPage_Loaded;
            ComboStatus.SelectionChanged += ComboStatus_SelectionChanged;
        }

        private void JobApplicationPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsCandidate)
            {
                CandidateForm.Visibility = Visibility.Visible;
                try
                {
                    using (var db = new DatabaseApplicationPersonalEntities())
                    {
                        int userId = CurrentUser.User.UserID;
                        var profile = db.Candidates.FirstOrDefault(c => c.UserID == userId);
                        if (profile != null)
                        {
                            FormFirstName.Text = profile.FirstName;
                            FormLastName.Text = profile.LastName;
                            FormMiddleName.Text = profile.MiddleName;
                            FormPhone.Text = profile.Phone;
                            FormCity.Text = profile.City;
                            FormPostalCode.Text = profile.PostalCode;
                        }
                    }
                }
                catch (Exception)
                {
                    FormMessage.Text = "Не удалось загрузить профиль. Проверьте подключение и обновление схемы базы.";
                    return;
                }

                var vacancies = ApplicationHelper.GetAvailableVacancies();
                PositionCombo.ItemsSource = vacancies;
                PositionCombo.SelectedValue = initialVacancyId;
                FormMessage.Text = vacancies.Count == 0 ? "Сейчас нет открытых вакансий." : "";
            }
            else if (CurrentUser.IsAdmin || CurrentUser.IsManager)
            {
                ManagementPanel.Visibility = Visibility.Visible;
                LoadApplications();
            }
        }

        /// <summary>
        /// Загружает все заявки из БД
        /// </summary>
        private void LoadApplications()
        {
            try
            {
                allApplications = ApplicationHelper.GetAllApplications();
                UpdateDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заявок: " + ex.Message);
            }
        }

        /// <summary>
        /// Обновляет таблицу с учётом выбранного фильтра по статусу
        /// </summary>
        private void UpdateDataGrid()
        {
            if (allApplications == null) return;

            string selectedStatus = (string)(ComboStatus.SelectedItem as ComboBoxItem)?.Content;

            if (selectedStatus == null || selectedStatus == "Все")
            {
                ApplicationsDataGrid.ItemsSource = allApplications.OrderByDescending(a => a.ApplicationDate).ToList();
            }
            else
            {
                var filtered = allApplications
                    .Where(a => a.Status == selectedStatus)
                    .OrderByDescending(a => a.ApplicationDate)
                    .ToList();
                ApplicationsDataGrid.ItemsSource = filtered;
            }
        }

        private void ComboStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }

        /// <summary>
        /// Кнопка Редактировать - открывает окно изменения статуса
        /// </summary>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            var button = sender as Button;
            if (!(button?.Tag is int applicationId))
                return;

            var dialog = new InterviewWorkflowWindow(applicationId) { Owner = Window.GetWindow(this) };
            dialog.ShowDialog();
            LoadApplications();
        }

        /// <summary>
        /// Кнопка Удалить - с подтверждением MessageBox
        /// </summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int applicationID = (int)(sender as Button).Tag;
                var application = allApplications.FirstOrDefault(a => a.ApplicationID == applicationID);

                if (application == null) return;

                // Подтверждение удаления
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить заявку от {application.CandidateName} " +
                    $"на должность {application.VacancyName}?\n\n" +
                    "Это действие нельзя будет отменить.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (ApplicationHelper.DeleteApplication(applicationID))
                    {
                        LoadApplications();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            ComboStatus.SelectedIndex = 0;
            LoadApplications();
        }

        private void HireButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
            {
                MessageBox.Show("Оформлять кандидатов на работу могут только HR-менеджер и администратор.",
                    "Недостаточно прав", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            selectedHireApplication = ApplicationsDataGrid.SelectedItem as ApplicationViewModel;
            if (selectedHireApplication == null)
            {
                MessageBox.Show("Выберите заявку для оформления кандидата.", "Нет выбора",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (selectedHireApplication.Status != "Ответы отправлены" && selectedHireApplication.Status != "Принят")
            {
                MessageBox.Show("Оформление доступно после получения ответов кандидата.", "Проверка статуса",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            HireCandidateText.Text = selectedHireApplication.CandidateName;
            HireVacancyText.Text = selectedHireApplication.VacancyName;
            HireDepartmentText.Text = selectedHireApplication.DepartmentName;
            HireDatePicker.SelectedDate = DateTime.Today;
            HireSalaryTextBox.Clear();
            HireContractTextBox.Clear();
            HireOverlay.Visibility = Visibility.Visible;
        }

        private void ConfirmHireButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedHireApplication == null)
                return;

            if (!HireDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите дату выхода на работу.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal salary;
            if (!decimal.TryParse(HireSalaryTextBox.Text.Trim(), out salary) || salary < 0)
            {
                MessageBox.Show("Введите корректный неотрицательный оклад.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string contractNumber = HireContractTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(contractNumber) || contractNumber.Length > 50)
            {
                MessageBox.Show("Укажите номер договора длиной не более 50 символов.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ApplicationHelper.HireApplication(selectedHireApplication.ApplicationID,
                HireDatePicker.SelectedDate.Value, salary, contractNumber))
            {
                HireOverlay.Visibility = Visibility.Collapsed;
                selectedHireApplication = null;
                LoadApplications();
                MessageBox.Show("Сотрудник оформлен, заявка переведена в статус «Принят».", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelHireButton_Click(object sender, RoutedEventArgs e)
        {
            HireOverlay.Visibility = Visibility.Collapsed;
            selectedHireApplication = null;
        }

        private void PositionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubmitButton != null)
                SubmitButton.IsEnabled = PositionCombo.SelectedItem != null;
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsCandidate || !(PositionCombo.SelectedValue is int vacancyId))
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    int userId = CurrentUser.User.UserID;
                    var candidate = db.Candidates.FirstOrDefault(c => c.UserID == userId);
                    if (candidate == null)
                    {
                        FormMessage.Text = "Профиль кандидата не найден.";
                        return;
                    }

                    var application = new Applications
                    {
                        LastName = FormLastName.Text.Trim(),
                        FirstName = FormFirstName.Text.Trim(),
                        MiddleName = FormMiddleName.Text.Trim(),
                        Phone = FormPhone.Text.Trim(),
                        City = FormCity.Text.Trim(),
                        PostalCode = FormPostalCode.Text.Trim(),
                        CandidateID = candidate.CandidateID,
                        VacancyID = vacancyId
                    };

                    if (new[] { application.FirstName, application.Phone,
                        application.City, application.PostalCode }.Any(string.IsNullOrWhiteSpace))
                    {
                        FormMessage.Text = "Заполните имя, телефон, город и почтовый индекс.";
                        return;
                    }

                    if (ApplicationHelper.CreateApplication(application))
                    {
                        if (ApplicationHost != null)
                            ApplicationHost.DialogResult = true;
                        else
                            NavigationService.Navigate(new ApplicationPage());
                    }
                }
            }
            catch (Exception ex)
            {
                FormMessage.Text = "Не удалось отправить заявку: " + ex.Message;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (ApplicationHost != null)
                ApplicationHost.Close();
            else if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
