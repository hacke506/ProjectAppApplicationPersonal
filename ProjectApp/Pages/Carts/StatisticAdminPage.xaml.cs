using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ProjectApp.Pages.Carts
{
    public partial class StatisticAdminPage : Page
    {
        public StatisticAdminPage()
        {
            InitializeComponent();
            Loaded += StatisticAdminPage_Loaded;
        }

        private void StatisticAdminPage_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeComboBox();
            LoadStatistics();
        }

        private void InitializeComboBox()
        {
            if (StatisticTypeCombo.Items.Count > 0)
                return;

            StatisticTypeCombo.Items.Add("По статусам заявок");
            StatisticTypeCombo.Items.Add("По статусам интервью");
            StatisticTypeCombo.Items.Add("По вакансиям");
            StatisticTypeCombo.SelectedIndex = 0;
            StatisticTypeCombo.SelectionChanged += StatisticTypeCombo_SelectionChanged;
        }

        private void StatisticTypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                int selectedIndex = StatisticTypeCombo.SelectedIndex;

                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    var statisticsData = new List<StatisticItem>();

                    if (selectedIndex == 0)
                    {
                        var applications = db.Applications.ToList();
                        var statusGroups = new Dictionary<string, int>();

                        foreach (var app in applications)
                        {
                            string status = string.IsNullOrEmpty(app.Status) ? "Неизвестно" : app.Status;
                            if (!statusGroups.ContainsKey(status))
                                statusGroups[status] = 0;
                            statusGroups[status]++;
                        }

                        foreach (var item in statusGroups)
                        {
                            statisticsData.Add(new StatisticItem { Name = item.Key, Count = item.Value });
                        }

                        if (statisticsData.Count == 0)
                        {
                            statisticsData.Add(new StatisticItem { Name = "Нет заявок", Count = 0 });
                        }
                    }
                    else if (selectedIndex == 1)
                    {
                        var interviews = db.Interviews.ToList();
                        var statusGroups = new Dictionary<string, int>();

                        foreach (var interview in interviews)
                        {
                            string status = string.IsNullOrEmpty(interview.Status) ? "Неизвестно" : interview.Status;
                            if (!statusGroups.ContainsKey(status))
                                statusGroups[status] = 0;
                            statusGroups[status]++;
                        }

                        foreach (var item in statusGroups)
                        {
                            statisticsData.Add(new StatisticItem { Name = item.Key, Count = item.Value });
                        }

                        if (statisticsData.Count == 0)
                        {
                            statisticsData.Add(new StatisticItem { Name = "Нет собеседований", Count = 0 });
                        }
                    }
                    else if (selectedIndex == 2)
                    {
                        statisticsData = db.Vacancies.GroupBy(v => v.Status)
                            .Select(g => new StatisticItem { Name = g.Key, Count = g.Count() })
                            .ToList();
                    }

                    DrawPieChart(statisticsData);

                    StatisticsList.ItemsSource = statisticsData;

                    TotalCount.Text = statisticsData.Sum(x => x.Count).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке статистики: " + ex.Message);
            }
        }

        private void DrawPieChart(List<StatisticItem> data)
        {
            ChartCanvas.Children.Clear();

            if (data.Count == 0 || data.Sum(x => x.Count) == 0)
            {
                TextBlock noData = new TextBlock { Text = "Нет данных", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                Canvas.SetLeft(noData, ChartCanvas.Width / 2 - 40);
                Canvas.SetTop(noData, ChartCanvas.Height / 2 - 15);
                ChartCanvas.Children.Add(noData);
                return;
            }

            Color[] colors = new[]
            {
                Color.FromRgb(46, 147, 185),
                Color.FromRgb(248, 151, 55),
                Color.FromRgb(39, 174, 96),
                Color.FromRgb(231, 64, 65),
                Color.FromRgb(149, 91, 212),
                Color.FromRgb(243, 156, 18)
            };

            double centerX = ChartCanvas.Width / 2 - 50;
            double centerY = ChartCanvas.Height / 2;
            double radius = Math.Min(centerX - 20, ChartCanvas.Height / 2 - 20);

            double currentAngle = 0;
            int colorIndex = 0;

            foreach (var item in data)
            {
                double percentage = (double)item.Count / data.Sum(x => x.Count);
                double angle = percentage * 360;

                Path pie = new Path
                {
                    Fill = new SolidColorBrush(colors[colorIndex % colors.Length]),
                    Stroke = new SolidColorBrush(Colors.White),
                    StrokeThickness = 2
                };

                PathGeometry geo = new PathGeometry();
                PathFigure fig = new PathFigure();

                Point startPoint = GetPointOnCircle(centerX, centerY, radius, currentAngle);
                fig.StartPoint = startPoint;

                Point endPoint = GetPointOnCircle(centerX, centerY, radius, currentAngle + angle);

                ArcSegment arc = new ArcSegment
                {
                    Point = endPoint,
                    Size = new Size(radius, radius),
                    IsLargeArc = angle > 180,
                    SweepDirection = SweepDirection.Clockwise
                };
                fig.Segments.Add(arc);

                LineSegment line = new LineSegment { Point = new Point(centerX, centerY) };
                fig.Segments.Add(line);
                fig.IsClosed = true;

                geo.Figures.Add(fig);
                pie.Data = angle >= 360
                    ? (Geometry)new EllipseGeometry(new Point(centerX, centerY), radius, radius)
                    : geo;

                Canvas.SetZIndex(pie, 1);
                ChartCanvas.Children.Add(pie);

                TextBlock textBlock = new TextBlock
                {
                    Text = Math.Round(percentage * 100, 1) + "%",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 12,
                    FontWeight = FontWeights.Bold
                };

                double textAngle = currentAngle + angle / 2;
                double textRadius = radius * 0.6;
                Point textPoint = GetPointOnCircle(centerX, centerY, textRadius, textAngle);

                Canvas.SetLeft(textBlock, textPoint.X - 20);
                Canvas.SetTop(textBlock, textPoint.Y - 10);
                Canvas.SetZIndex(textBlock, 2);
                ChartCanvas.Children.Add(textBlock);

                currentAngle += angle;
                colorIndex++;
            }
        }

        private Point GetPointOnCircle(double centerX, double centerY, double radius, double angleInDegrees)
        {
            double angleInRadians = angleInDegrees * Math.PI / 180;
            double x = centerX + radius * Math.Cos(angleInRadians);
            double y = centerY + radius * Math.Sin(angleInRadians);
            return new Point(x, y);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }
    }

    public class StatisticItem
    {
        public string Name { get; set; }
        public int Count { get; set; }
    }
}
