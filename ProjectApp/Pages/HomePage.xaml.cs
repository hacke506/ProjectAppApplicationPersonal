using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            Loaded += RefreshHome;
        }

        private void RefreshHome(object sender, RoutedEventArgs e)
        {
            TxtFeatures.Text = "";
            TxtRole.Text = "";
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    int userId = CurrentUser.User?.UserID ?? 0;
                    var user = db.Users.SingleOrDefault(u => u.UserID == userId && u.IsActive);
                    if (user == null || user.RoleID != CurrentUser.User?.RoleID)
                    {
                        CurrentUser.Clear();
                        NavigationService?.Navigate(new AuthPage.LoginPage());
                        return;
                    }

                    var firstName = db.Candidates.Where(c => c.UserID == userId).Select(c => c.FirstName).FirstOrDefault();
                    Welcome.Text = "Добро пожаловать, " + (string.IsNullOrWhiteSpace(firstName) ? user.Login : firstName.Trim()) + "!";
                    TxtRole.Text = db.Roles.Where(r => r.RoleID == user.RoleID)
                        .Select(r => r.RoleName).Single();
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    if (CurrentUser.IsAdmin)
                    {
                        SummaryTitle.Text = "Сводка по компании";
                        TxtFeatures.Text = $"Пользователей: {db.Users.Count()}\n" +
                            $"Открытых вакансий: {db.Vacancies.Count(v => v.Status == "Открыта")}\n" +
                            $"Сотрудников: {db.Employees.Count()}";
                    }
                    else if (CurrentUser.IsManager)
                    {
                        SummaryTitle.Text = "План работы";
                        var now = DateTime.UtcNow;
                        var meetings = db.InterviewSlots.Where(s => s.Interviews.SelectedSlotID == s.SlotID &&
                            s.Interviews.InterviewerID == userId && s.Interviews.Applications.Status == "Собеседование" &&
                            s.StartsAtUtc >= now).OrderBy(s => s.StartsAtUtc).Take(3)
                            .Select(s => new { s.StartsAtUtc, s.Interviews.Applications.Vacancies.Position,
                                s.Interviews.ApplicationID }).ToList();
                        TxtFeatures.Text = $"Новых заявок: {db.Applications.Count(a => a.Status == "На рассмотрении")}\n" +
                            $"Ответов на проверке: {db.Applications.Count(a => a.Status == "Ответы отправлены")}\n\n" +
                            (meetings.Count == 0 ? "У вас пока нет назначенных собеседований." :
                            "Ваши ближайшие собеседования\n" + string.Join("\n", meetings.Select(m =>
                                $"{LocalTime(m.StartsAtUtc)}  ·  {m.Position}  ·  №{m.ApplicationID}")));
                    }
                    else if (CurrentUser.IsCandidate)
                    {
                        SummaryTitle.Text = "Моя заявка";
                        var last = db.Applications.Where(a => a.Candidates.UserID == userId)
                            .OrderByDescending(a => a.ApplicationDate).ThenByDescending(a => a.ApplicationID)
                            .Select(a => new { a.Vacancies.Position, a.Status, a.SchedulingDeadlineUtc }).FirstOrDefault();
                        TxtFeatures.Text = last == null ? "Выберите должность в разделе «Вакансии»." :
                            $"{last.Position}  ·  {last.Status}";
                        if (last?.SchedulingDeadlineUtc != null && last.Status == "Ожидает записи")
                            TxtFeatures.Text += "\nВыберите время в разделе «Заявки» до " + LocalTime(last.SchedulingDeadlineUtc.Value);
                        var profile = db.Candidates.FirstOrDefault(c => c.UserID == userId);
                        if (profile == null || new[] { profile.FirstName, profile.Phone, profile.City, profile.PostalCode }
                            .Any(string.IsNullOrWhiteSpace))
                            TxtFeatures.Text += "\n\nЗаполните имя, телефон, город и индекс в профиле. Они подставятся в новую заявку.";
                    }
                    UpdatedAt.Text = "Обновлено в " + DateTime.Now.ToString("HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                UpdatedAt.Text = "Ошибка обновления";
                TxtFeatures.Text = "Не удалось получить данные. " + ex.GetBaseException().Message;
            }
        }

        private static string LocalTime(DateTime utc)
        {
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd.MM.yyyy HH:mm");
        }
    }
}
