using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages.Carts
{
    public partial class StatisticHRPage : Page
    {
        public StatisticHRPage()
        {
            InitializeComponent();
            Loaded += RefreshButton_Click;
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsManager && !CurrentUser.IsAdmin)
                return;

            VacancyChart.ItemsSource = null;
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var rows = db.Vacancies.Select(v => new
                    {
                        v.Position,
                        Count = v.Applications.Count()
                    }).OrderByDescending(v => v.Count).ThenBy(v => v.Position).ToList();

                    int maximum = Math.Max(1, rows.Select(v => v.Count).DefaultIfEmpty().Max());
                    VacancyChart.ItemsSource = rows.Select(v => new { v.Position, v.Count, Maximum = maximum }).ToList();
                    StatusText.Text = rows.Count == 0 ? "Вакансий пока нет." : "";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "Не удалось загрузить статистику: " + ex.Message;
            }
        }
    }
}