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

namespace ProjectApp.Pages.Carts
{
    public partial class CandidatePage : Page
    {
        private List<CandidateViewModel> allCandidates = new List<CandidateViewModel>();

        public CandidatePage()
        {
            InitializeComponent();
            Loaded += CandidatePage_Loaded;
        }

        private void CandidatePage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCandidates();
        }

        private void LoadCandidates()
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    allCandidates = (from c in db.Candidates
                                    where c.Users.RoleID == 3
                                    select new CandidateViewModel
                                    {
                                        CandidateID = c.CandidateID,
                                        FirstName = c.FirstName,
                                        LastName = c.LastName,
                                        Phone = c.Phone,
                                        Email = c.Users != null ? c.Users.Email : "",
                                        Experience = c.Applications.OrderByDescending(a => a.ApplicationDate)
                                            .ThenByDescending(a => a.ApplicationID).Select(a => a.Experience).FirstOrDefault()
                                    }).ToList();
                }

                CandidatesDataGrid.ItemsSource = allCandidates;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке кандидатов: " + ex.Message);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allCandidates == null) return;

            string search = TxtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search))
            {
                CandidatesDataGrid.ItemsSource = allCandidates;
            }
            else
            {
                var filtered = allCandidates.Where(c =>
                    (c.FirstName ?? "").ToLower().Contains(search) ||
                    (c.LastName ?? "").ToLower().Contains(search) ||
                    (c.Phone ?? "").Contains(search)).ToList();

                CandidatesDataGrid.ItemsSource = filtered;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if ((!CurrentUser.IsAdmin && !CurrentUser.IsManager) || !((sender as Button)?.Tag is int candidateID))
                    return;
                var candidate = allCandidates.FirstOrDefault(c => c.CandidateID == candidateID);

                if (candidate == null) return;

                var editWindow = new Windows.EditCandidateWindow(candidateID) { Owner = Window.GetWindow(this) };
                if (editWindow.ShowDialog() == true)
                {
                    LoadCandidates();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии редактирования: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if ((!CurrentUser.IsAdmin && !CurrentUser.IsManager) || !((sender as Button)?.Tag is int candidateID))
                    return;
                var candidate = allCandidates.FirstOrDefault(c => c.CandidateID == candidateID);

                if (candidate == null) return;

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить кандидата {candidate.FirstName} {candidate.LastName}?\n\n" +
                    "Это действие нельзя будет отменить.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using (var db = new DatabaseApplicationPersonalEntities())
                    {
                        var candToDelete = db.Candidates.FirstOrDefault(c => c.CandidateID == candidateID && c.Users.RoleID == 3);
                        if (candToDelete != null)
                        {
                            if (db.Applications.Any(a => a.CandidateID == candidateID))
                            {
                                MessageBox.Show(
                                    "Нельзя удалить кандидата: у него есть заявки. Сначала удалите связанные заявки.",
                                    "Удаление невозможно",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                                return;
                            }

                            db.Candidates.Remove(candToDelete);
                            db.SaveChanges();

                            MessageBox.Show("Кандидат успешно удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadCandidates();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var accounts = db.Users.Where(u => u.RoleID == 3 && u.IsActive &&
                        !db.Candidates.Any(c => c.UserID == u.UserID))
                        .OrderBy(u => u.Login).Select(u => new { u.UserID, u.Login }).ToList();
                    if (accounts.Count == 0)
                    {
                        MessageBox.Show("У всех активных пользователей уже есть профиль. Новый аккаунт создаётся при регистрации.");
                        return;
                    }

                    var account = new ComboBox { ItemsSource = accounts, DisplayMemberPath = "Login",
                        SelectedValuePath = "UserID", SelectedIndex = 0, MinHeight = 30 };
                    var input = new TextBox { MaxLength = 50, MinHeight = 30 };
                    var save = new Button { Content = "Сохранить", IsDefault = true, MinHeight = 30, Margin = new Thickness(0, 10, 0, 4) };
                    var cancel = new Button { Content = "Отмена", IsCancel = true, MinHeight = 30 };

                    var fields = new StackPanel { Margin = new Thickness(16) };
                    fields.Children.Add(new TextBlock { Text = "Аккаунт" });
                    fields.Children.Add(account);
                    fields.Children.Add(new TextBlock { Text = "Имя", Margin = new Thickness(0, 8, 0, 0) });
                    fields.Children.Add(input);
                    fields.Children.Add(save);
                    fields.Children.Add(cancel);

                    var dialog = new Window
                    {
                        Title = "Новый профиль кандидата",
                        Owner = Window.GetWindow(this),
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Width = 340,
                        SizeToContent = SizeToContent.Height,
                        Content = fields
                    };
                    save.Click += (o, args) =>
                    {
                        if (!(account.SelectedValue is int userId) || string.IsNullOrWhiteSpace(input.Text))
                        {
                            MessageBox.Show(dialog, "Выберите аккаунт и введите имя.");
                            return;
                        }

                        try
                        {
                            using (var writeDb = new DatabaseApplicationPersonalEntities())
                            {
                                if (!writeDb.Users.Any(u => u.UserID == userId && u.RoleID == 3 && u.IsActive) ||
                                    writeDb.Candidates.Any(c => c.UserID == userId))
                                    throw new InvalidOperationException("Аккаунт больше недоступен для создания профиля.");

                                writeDb.Candidates.Add(new Candidates { UserID = userId, FirstName = input.Text.Trim() });
                                writeDb.SaveChanges();
                            }
                            dialog.DialogResult = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(dialog, "Не удалось создать профиль: " + ex.GetBaseException().Message);
                        }
                    };

                    if (dialog.ShowDialog() == true)
                        LoadCandidates();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить аккаунты: " + ex.GetBaseException().Message);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadCandidates();
        }
    }

    public class CandidateViewModel
    {
        public int CandidateID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int? Experience { get; set; }
    }
}

