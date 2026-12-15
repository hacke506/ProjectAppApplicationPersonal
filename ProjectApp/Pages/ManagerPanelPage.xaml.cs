using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class ManagerPanelPage : Page
    {
        private List<ApplicationViewModel> applications = new List<ApplicationViewModel>();

        public ManagerPanelPage()
        {
            InitializeComponent();
            Loaded += (sender, args) => LoadApplications();
        }

        private void LoadApplications()
        {
            if (!CurrentUser.IsManager)
                return;

            applications = ApplicationHelper.GetAllApplications()
                .OrderByDescending(a => a.ApplicationDate)
                .ToList();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (ManagerApplicationsDataGrid == null || TxtSearch == null)
                return;

            string search = TxtSearch.Text.Trim();
            ManagerApplicationsDataGrid.ItemsSource = applications.Where(a =>
                (a.CandidateName ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (a.VacancyName ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                a.ApplicationID.ToString().Contains(search)).ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadApplications();
        }

        private void OpenApplication_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsManager)
                return;

            var selected = ManagerApplicationsDataGrid.SelectedItem as ApplicationViewModel;
            if (selected == null)
            {
                MessageBox.Show("Выберите заявку в таблице.");
                return;
            }

            var dialog = new Carts.InterviewWorkflowWindow(selected.ApplicationID)
            {
                Owner = Window.GetWindow(this)
            };
            dialog.ShowDialog();
            LoadApplications();
        }

        private void ApplicationsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ApplicationPage());
        }

        private void InterviewsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new InterviewsPage());
        }

        private void StatisticButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsManager)
                SectionNavigation.ShowCard(this, new Carts.StatisticHRPage(), "Заявки по должностям");
        }
    }
}
