using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages.Carts
{
    public partial class InterviewWorkflowWindow : Window
    {
        private const string Pending = "На рассмотрении";
        private const string AwaitingSlot = "Ожидает записи";
        private const string Scheduled = "Собеседование";
        private const string Answered = "Ответы отправлены";

        private readonly int applicationId;
        private readonly bool staff;
        private readonly Dictionary<int, TextBox> answers = new Dictionary<int, TextBox>();
        private TextBox interviewDate;
        private readonly List<TextBox> timesInput = new List<TextBox>();
        private readonly List<TextBox> questionsInput = new List<TextBox>();
        private TextBox hireDate;
        private TextBox salary;
        private TextBox contract;
        private ComboBox slots;
        private string originalStatus;

        public InterviewWorkflowWindow(int applicationId)
        {
            this.applicationId = applicationId;
            staff = CurrentUser.IsAdmin || CurrentUser.IsManager;
            InitializeComponent();
            Loaded += (sender, args) => LoadForm();
        }

        private Applications FindApplication(DatabaseApplicationPersonalEntities db)
        {
            var user = CurrentUser.User;
            if (user == null)
                throw new InvalidOperationException("Войдите в систему.");

            bool canManage = CurrentUser.IsAdmin || CurrentUser.IsManager;
            var application = db.Applications.SingleOrDefault(a => a.ApplicationID == applicationId &&
                (canManage || a.Candidates.UserID == user.UserID));

            if (application == null || (!canManage && !CurrentUser.IsCandidate))
                throw new InvalidOperationException("Заявка недоступна.");

            return application;
        }

        private void LoadForm()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    var application = FindApplication(db);
                    originalStatus = application.Status;
                    Heading.Text = application.Vacancies.Position;
                    StatusText.Text = application.Status;
                    var interview = application.Interviews
                        .OrderByDescending(i => i.InterviewID).FirstOrDefault();

                    if (staff)
                    {
                        LoadStaffForm(application, interview);
                        return;
                    }

                    if (interview == null)
                        return;

                    if (application.Status == AwaitingSlot)
                    {
                        AddLabel("Выберите удобное время");
                        slots = new ComboBox { MinHeight = 32, DisplayMemberPath = "Label" };
                        slots.ItemsSource = interview.InterviewSlots
                            .Where(s => s.StartsAtUtc > DateTime.UtcNow)
                            .OrderBy(s => s.StartsAtUtc)
                            .Select(s => new SlotOption { Id = s.SlotID, Label = LocalTime(s.StartsAtUtc) })
                            .ToList();
                        Fields.Children.Add(slots);
                        if (application.SchedulingDeadlineUtc.HasValue)
                            StatusText.Text = "Выбрать время до " + LocalTime(application.SchedulingDeadlineUtc.Value);
                        ShowSave("Подтвердить время");
                    }
                    else if (application.Status == Scheduled && interview.SelectedSlotID.HasValue)
                    {
                        var slot = interview.InterviewSlots.Single(s => s.SlotID == interview.SelectedSlotID);
                        StatusText.Text = "Собеседование: " + LocalTime(slot.StartsAtUtc);
                        if (slot.StartsAtUtc <= DateTime.UtcNow)
                        {
                            ShowQuestions(interview, true);
                            ShowSave("Отправить ответы");
                        }
                        else
                        {
                            AddLabel("Вопросы откроются в выбранное время. Откройте окно снова в начале собеседования.");
                        }
                    }
                    else if (application.Status == Answered || application.Status == "Принят" ||
                        application.Status == "Отказано")
                    {
                        ShowQuestions(interview, false);
                    }
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "Не удалось открыть заявку: " + ex.GetBaseException().Message;
            }
        }

        private void LoadStaffForm(Applications application, Interviews interview)
        {
            var profile = application.Candidates;
            string name = string.Join(" ", new[] { application.LastName ?? profile.LastName,
                application.FirstName ?? profile.FirstName, application.MiddleName ?? profile.MiddleName }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            AddLabel(name);
            AddLabel("Телефон: " + (application.Phone ?? profile.Phone ?? "не указан"));
            AddLabel("Опыт по специальности (лет): " + (application.Experience?.ToString() ?? "не указан"));
            string address = string.Join(", ", new[] { application.City ?? profile.City,
                application.PostalCode ?? profile.PostalCode }.Where(part => !string.IsNullOrWhiteSpace(part)));
            if (address.Length > 0)
                AddLabel(address);
            RejectButton.Visibility = application.Status == Pending || application.Status == AwaitingSlot ||
                application.Status == Scheduled || application.Status == Answered
                ? Visibility.Visible : Visibility.Collapsed;

            if (application.Status == Pending)
            {
                ShowSave("Одобрить заявку");
                return;
            }

            if (interview == null)
                return;

            if (interview.SelectedSlotID.HasValue)
            {
                var slot = interview.InterviewSlots.Single(s => s.SlotID == interview.SelectedSlotID);
                AddLabel("Выбранное время: " + LocalTime(slot.StartsAtUtc));
            }

            if (application.Status == Answered)
                ShowSave("Принять на работу");

            ShowQuestions(interview, false);
        }

        private void ShowInvitation()
        {
            AddLabel("Дата собеседования (дд.мм.гггг)");
            interviewDate = AddTextBox("", 10);
            interviewDate.AcceptsReturn = false;
            interviewDate.MinHeight = 32;
            AddInputGroup("Время (чч:мм)", timesInput, 5);
            AddInputGroup("Вопросы кандидату", questionsInput, 1000);
            StatusText.Text = "Заявка будет одобрена при отправке приглашения.";
            ShowSave("Отправить приглашение");
            interviewDate.Focus();
        }

        private void AddInputGroup(string title, List<TextBox> inputs, int limit)
        {
            var header = new DockPanel { Margin = new Thickness(0, 10, 0, 6) };
            var add = new Button { Content = "+", Width = 32, Height = 30,
                ToolTip = limit == 5 ? "Добавить время" : "Добавить вопрос" };
            DockPanel.SetDock(add, Dock.Right);
            header.Children.Add(add);
            header.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center });
            Fields.Children.Add(header);
            var rows = new StackPanel();
            Fields.Children.Add(rows);
            add.Click += (sender, args) =>
            {
                var row = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
                var input = new TextBox { MaxLength = limit, MinHeight = limit == 5 ? 32 : 54,
                    Padding = new Thickness(7), TextWrapping = TextWrapping.Wrap, AcceptsReturn = limit > 5 };
                var remove = new Button { Content = "×", ToolTip = "Удалить", Width = 32, Height = 30,
                    Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Top };
                remove.Click += (source, click) =>
                {
                    if (inputs.Count == 1) { input.Clear(); return; }
                    inputs.Remove(input);
                    rows.Children.Remove(row);
                };
                DockPanel.SetDock(remove, Dock.Right);
                row.Children.Add(remove);
                row.Children.Add(input);
                rows.Children.Add(row);
                inputs.Add(input);
                input.Focus();
                input.BringIntoView();
            };
            add.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }

        private void ShowQuestions(Interviews interview, bool editable)
        {
            foreach (var question in interview.InterviewQuestions.OrderBy(q => q.DisplayOrder))
            {
                AddLabel(question.DisplayOrder + ". " + question.QuestionText);
                string value = question.InterviewAnswers?.AnswerText;
                if (editable)
                    answers.Add(question.QuestionID, AddTextBox(value, 4000));
                else
                    AddLabel(string.IsNullOrWhiteSpace(value) ? "Ответ пока не отправлен." : value);
            }
        }

        private void AddLabel(string text)
        {
            Fields.Children.Add(new TextBlock
            {
                Text = text,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 6, 0, 4)
            });
        }

        private TextBox AddTextBox(string text, int maxLength)
        {
            var input = new TextBox
            {
                Text = text ?? "",
                MaxLength = maxLength,
                MinHeight = 58,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            };
            Fields.Children.Add(input);
            return input;
        }

        private void ShowSave(string caption)
        {
            SaveButton.Content = caption;
            SaveButton.Visibility = Visibility.Visible;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (staff && originalStatus == Pending && interviewDate == null)
            {
                ShowInvitation();
                return;
            }
            if (staff && originalStatus == Answered)
            {
                if (hireDate == null)
                {
                    AddLabel("Дата выхода (дд.мм.гггг)");
                    hireDate = AddTextBox(DateTime.Today.ToString("dd.MM.yyyy"), 10);
                    AddLabel("Оклад");
                    salary = AddTextBox("", 15);
                    AddLabel("Номер договора");
                    contract = AddTextBox("", 50);
                    foreach (var field in new[] { hireDate, salary, contract })
                    {
                        field.AcceptsReturn = false;
                        field.MinHeight = 32;
                    }
                    ShowSave("Оформить сотрудника");
                    contract.BringIntoView();
                    salary.Focus();
                    return;
                }
                if (!DateTime.TryParseExact(hireDate.Text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date) || !decimal.TryParse(salary.Text, out var amount))
                {
                    StatusText.Text = "Проверьте дату выхода и оклад.";
                    return;
                }
                if (ApplicationHelper.HireApplication(applicationId, date, amount, contract.Text))
                    DialogResult = true;
                return;
            }
            SaveChange((db, application) =>
            {
                if (staff && application.Status == Pending)
                    OfferInterview(db, application);
                else if (!staff && application.Status == AwaitingSlot)
                    SelectSlot(db, application);
                else if (!staff && application.Status == Scheduled)
                    SubmitAnswers(db, application);
                else
                    throw new InvalidOperationException("Действие больше недоступно.");
            });
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (!staff || MessageBox.Show(this, "Отклонить заявку?", "Рассмотрение заявки",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            SaveChange((db, application) =>
            {
                if (application.Status != Pending && application.Status != AwaitingSlot &&
                    application.Status != Scheduled && application.Status != Answered)
                    throw new InvalidOperationException("Заявку уже нельзя отклонить.");

                var interview = application.Interviews
                    .OrderByDescending(i => i.InterviewID).FirstOrDefault();
                if (interview != null && interview.Status != "Завершено")
                    interview.Status = "Отменено";
                application.Status = "Отказано";
                application.SchedulingDeadlineUtc = null;
            });
        }

        private void SaveChange(Action<DatabaseApplicationPersonalEntities, Applications> change)
        {
            if (staff != (CurrentUser.IsAdmin || CurrentUser.IsManager))
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                    {
                        var application = FindApplication(db);
                        if (application.Status != originalStatus)
                            throw new InvalidOperationException("Статус изменился. Откройте заявку снова.");

                        change(db, application);
                        db.SaveChanges();
                        transaction.Commit();
                    }
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                StatusText.Text = "Не удалось сохранить: " + ex.GetBaseException().Message;
            }
        }

        private void OfferInterview(DatabaseApplicationPersonalEntities db, Applications application)
        {
            var now = DateTime.UtcNow;
            var deadline = now.AddDays(5);
            var questions = questionsInput.Select(q => q.Text.Trim()).ToArray();
            var requestedSlots = timesInput.Select(t => interviewDate.Text.Trim() + " " + t.Text.Trim()).ToArray();
            var times = new List<DateTime>();

            if (questions.Length == 0 || questions.Any(q => string.IsNullOrWhiteSpace(q) || q.Length > 1000) || requestedSlots.Length == 0)
                throw new InvalidOperationException("Введите хотя бы один вопрос и один вариант времени. Вопрос — до 1000 символов.");

            foreach (var value in requestedSlots)
            {
                DateTime local;
                if (!DateTime.TryParseExact(value, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out local) || TimeZoneInfo.Local.IsInvalidTime(local) ||
                    TimeZoneInfo.Local.IsAmbiguousTime(local))
                    throw new InvalidOperationException("Проверьте формат времени: дд.мм.гггг чч:мм.");

                var utc = TimeZoneInfo.ConvertTimeToUtc(local);
                if (utc <= now || utc > deadline)
                    throw new InvalidOperationException("Варианты времени должны быть в пределах ближайших пяти дней.");

                times.Add(utc);
            }

            if (times.Distinct().Count() != times.Count)
                throw new InvalidOperationException("Уберите повторяющееся время.");

            int staffId = CurrentUser.User.UserID;
            CheckAvailability(db, staffId, application.ApplicationID, times, 30);
            var interview = new Interviews
            {
                ApplicationID = application.ApplicationID,
                InterviewerID = staffId,
                InterviewDate = times.Min().ToLocalTime(),
                InterviewType = "Онлайн",
                Duration = 30,
                Status = "Запланировано",
                CreatedAt = DateTime.Now
            };

            foreach (var time in times)
                interview.InterviewSlots.Add(new InterviewSlots { StartsAtUtc = time });

            for (int i = 0; i < questions.Length; i++)
                interview.InterviewQuestions.Add(new InterviewQuestions
                {
                    CreatedByUserID = staffId,
                    DisplayOrder = i + 1,
                    QuestionText = questions[i]
                });

            db.Interviews.Add(interview);
            application.Status = AwaitingSlot;
            application.SchedulingDeadlineUtc = deadline;
        }

        private static void CheckAvailability(DatabaseApplicationPersonalEntities db, int staffId,
            int applicationId, List<DateTime> times, int duration)
        {
            var end = times.Max().AddMinutes(duration);
            var busy = db.InterviewSlots.Where(s => s.Interviews.InterviewerID == staffId &&
                s.Interviews.ApplicationID != applicationId && s.StartsAtUtc < end &&
                (s.Interviews.Applications.Status == AwaitingSlot ||
                 (s.Interviews.Applications.Status == Scheduled && s.Interviews.SelectedSlotID == s.SlotID)))
                .Select(s => new { s.StartsAtUtc, s.Interviews.Duration }).ToList();

            foreach (var time in times)
            {
                if (busy.Any(b => b.StartsAtUtc < time.AddMinutes(duration) &&
                    b.StartsAtUtc.AddMinutes(b.Duration) > time))
                    throw new InvalidOperationException("Время " + LocalTime(time) +
                        " уже занято у менеджера. Выберите другое время.");
            }
        }

        private void SelectSlot(DatabaseApplicationPersonalEntities db, Applications application)
        {
            var selected = slots?.SelectedItem as SlotOption;
            var interview = application.Interviews.OrderByDescending(i => i.InterviewID).FirstOrDefault();
            var slot = interview?.InterviewSlots.SingleOrDefault(s => s.SlotID == selected?.Id);
            var now = DateTime.UtcNow;

            if (slot == null || slot.StartsAtUtc <= now || !application.SchedulingDeadlineUtc.HasValue ||
                application.SchedulingDeadlineUtc.Value <= now || slot.StartsAtUtc > application.SchedulingDeadlineUtc.Value)
                throw new InvalidOperationException("Выберите доступный вариант времени до истечения срока.");

            CheckAvailability(db, interview.InterviewerID, application.ApplicationID,
                new List<DateTime> { slot.StartsAtUtc }, interview.Duration);
            interview.SelectedSlotID = slot.SlotID;
            interview.InterviewDate = DateTime.SpecifyKind(slot.StartsAtUtc, DateTimeKind.Utc).ToLocalTime();
            application.Status = Scheduled;
            application.SchedulingDeadlineUtc = null;
        }

        private void SubmitAnswers(DatabaseApplicationPersonalEntities db, Applications application)
        {
            var interview = application.Interviews.OrderByDescending(i => i.InterviewID).FirstOrDefault();
            var slot = interview?.InterviewSlots.SingleOrDefault(s => s.SlotID == interview.SelectedSlotID);
            var now = DateTime.UtcNow;
            if (slot == null || slot.StartsAtUtc > now || interview.InterviewQuestions.Count == 0)
                throw new InvalidOperationException("Вопросы ещё недоступны.");

            foreach (var question in interview.InterviewQuestions)
            {
                TextBox input;
                if (!answers.TryGetValue(question.QuestionID, out input) ||
                    string.IsNullOrWhiteSpace(input.Text) || question.InterviewAnswers != null)
                    throw new InvalidOperationException("Заполните каждый ответ. Если вопросы изменились, откройте заявку заново.");

                db.InterviewAnswers.Add(new InterviewAnswers
                {
                    QuestionID = question.QuestionID,
                    InterviewQuestions = question,
                    AnswerText = input.Text.Trim(),
                    SubmittedAtUtc = now
                });
            }

            interview.Status = "Завершено";
            application.Status = Answered;
        }

        private static string LocalTime(DateTime utc)
        {
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd.MM.yyyy HH:mm");
        }

        private sealed class SlotOption
        {
            public int Id { get; set; }
            public string Label { get; set; }
        }
    }
}
