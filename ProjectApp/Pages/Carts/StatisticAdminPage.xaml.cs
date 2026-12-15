using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using ProjectApp.Helpers;
using SkiaSharp;

namespace ProjectApp.Pages.Carts
{
    public partial class StatisticAdminPage : Page
    {
        private static readonly string[] Colors = { "3479AC", "21927B", "D69434", "8469BB",
            "C75868", "488F99", "738296", "BD678E", "748D3F", "986F50" };

        public StatisticAdminPage()
        {
            InitializeComponent();
            StatisticTypeCombo.Items.Add("Статусы заявок");
            StatisticTypeCombo.Items.Add("Статусы собеседований");
            StatisticTypeCombo.Items.Add("Статусы вакансий");
            StatisticTypeCombo.Items.Add("Заявки по должностям");
            if (CurrentUser.IsAdmin)
                StatisticTypeCombo.Items.Add("Доступ пользователей");
            StatisticTypeCombo.SelectedIndex = 0;
            StatisticTypeCombo.SelectionChanged += Refresh;
            Loaded += Refresh;
        }

        private void Refresh(object sender, RoutedEventArgs args)
        {
            Chart.Series = Array.Empty<ISeries>();
            Legend.ItemsSource = null;
            Summary.Text = "";
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager) return;
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    IQueryable<string> labels;
                    switch (StatisticTypeCombo.SelectedIndex)
                    {
                        case 0: labels = db.Applications.Select(a => a.Status); break;
                        case 1: labels = db.Interviews.Select(i => i.Status); break;
                        case 2: labels = db.Vacancies.Select(v => v.Status); break;
                        case 3: labels = db.Applications.Select(a => a.Vacancies.Position); break;
                        case 4 when CurrentUser.IsAdmin:
                            labels = db.Users.Select(u => u.IsActive ? "Доступ разрешён" : "Заблокированы");
                            break;
                        default: return;
                    }

                    var rows = labels.GroupBy(label => label).Select(g => new { Name = g.Key, Count = g.Count() })
                        .OrderByDescending(r => r.Count).ThenBy(r => r.Name).ToList();
                    int total = rows.Sum(r => r.Count);
                    var series = new List<ISeries>();
                    var legend = new List<object>();
                    foreach (var row in rows)
                    {
                        string name = row.Name ?? "Без названия";
                        string hex = Colors[series.Count % Colors.Length];
                        var color = SKColor.Parse("#" + hex);
                        series.Add(new PieSeries<int>
                        {
                            Name = name,
                            Values = new[] { row.Count },
                            Fill = new SolidColorPaint(color)
                        });
                        legend.Add(new { Name = name, Color = "#" + hex,
                            Value = $"{row.Count} · {row.Count * 100.0 / total:0.#}%" });
                    }
                    Chart.Series = series;
                    Legend.ItemsSource = legend;
                    Summary.Text = total == 0 ? "Данных пока нет." : $"Всего: {total}";
                }
            }
            catch (Exception ex)
            {
                Summary.Text = "Не удалось загрузить статистику. " + ex.GetBaseException().Message;
            }
        }
    }
}
