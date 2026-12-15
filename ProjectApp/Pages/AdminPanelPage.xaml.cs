using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class AdminPanelPage : Page
    {
        private List<UserRow> users = new List<UserRow>();

        public AdminPanelPage()
        {
            InitializeComponent();
            Loaded += (sender, args) =>
            {
                if (CurrentUser.IsAdmin)
                    LoadUsers();
                else
                    MessageBox.Show("Админ-панель доступна учётной записи администратора.");
            };
        }

        private void LoadUsers()
        {
            if (!CurrentUser.IsAdmin)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    users = db.Users.OrderBy(u => u.Login).Select(u => new UserRow
                    {
                        UserID = u.UserID,
                        Login = u.Login,
                        Email = u.Email,
                        RoleName = u.Roles.RoleName,
                        IsActive = u.IsActive
                    }).ToList();
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить пользователей: " + ex.GetBaseException().Message);
            }
        }

        private void ApplyFilter()
        {
            if (UsersDataGrid == null || TxtSearch == null || ComboRoleFilter == null)
                return;

            string search = TxtSearch.Text.Trim();
            string role = (ComboRoleFilter.SelectedItem as ComboBoxItem)?.Content as string;
            UsersDataGrid.ItemsSource = users.Where(u =>
                (string.IsNullOrEmpty(role) || role == "Все роли" || role == u.RoleName) &&
                (Matches(u.Login, search) || Matches(u.Email, search))).ToList();
        }

        private static bool Matches(string value, string search)
        {
            return (value ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ComboRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private UserRow SelectedUser()
        {
            if (!CurrentUser.IsAdmin)
                return null;

            var selected = UsersDataGrid.SelectedItem as UserRow;
            if (selected == null)
                MessageBox.Show("Выберите пользователя в таблице.");
            else if (selected.UserID == CurrentUser.User.UserID)
            {
                MessageBox.Show("Свою роль и статус здесь изменить нельзя.");
                selected = null;
            }
            return selected;
        }

        private void BtnChangeRole_Click(object sender, RoutedEventArgs e)
        {
            var selected = SelectedUser();
            if (selected == null)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var user = db.Users.Single(u => u.UserID == selected.UserID);
                    var roles = db.Roles.Where(r => r.RoleID == 1 || r.RoleID == 2 || r.RoleID == 3)
                        .OrderBy(r => r.RoleID).ToList();
                    var choices = new ComboBox
                    {
                        ItemsSource = roles,
                        DisplayMemberPath = "RoleName",
                        SelectedValuePath = "RoleID",
                        SelectedValue = user.RoleID,
                        MinHeight = 30
                    };
                    var dialog = new Window
                    {
                        Title = "Роль пользователя",
                        Owner = Window.GetWindow(this),
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        ShowInTaskbar = false,
                        SizeToContent = SizeToContent.Height,
                        ResizeMode = ResizeMode.NoResize,
                        Width = 340
                    };
                    var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                    var cancel = new Button { Content = "Отмена", IsCancel = true, Padding = new Thickness(12, 5, 12, 5) };
                    var save = new Button { Content = "Сохранить", IsDefault = true, Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(8, 0, 0, 0) };
                    save.Click += (o, args) =>
                    {
                        if (choices.SelectedValue is int)
                            dialog.DialogResult = true;
                    };
                    buttons.Children.Add(cancel);
                    buttons.Children.Add(save);

                    var content = new StackPanel { Margin = new Thickness(16) };
                    content.Children.Add(new TextBlock { Text = user.Login, Margin = new Thickness(0, 0, 0, 8) });
                    content.Children.Add(choices);
                    buttons.Margin = new Thickness(0, 12, 0, 0);
                    content.Children.Add(buttons);
                    dialog.Content = content;

                    if (dialog.ShowDialog() == true && choices.SelectedValue is int roleId)
                        SaveUserChange(selected.UserID, account => account.RoleID = roleId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить роль: " + ex.GetBaseException().Message);
            }
        }

        private void UserSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BtnBlockUser == null) return;
            var row = UsersDataGrid.SelectedItem as UserRow;
            BtnBlockUser.IsEnabled = row != null && row.UserID != CurrentUser.User?.UserID;
            BtnBlockUser.Content = row?.IsActive == false ? "Разблокировать" : "Заблокировать";
            BtnBlockUser.Background = row?.IsActive == false ? System.Windows.Media.Brushes.SeaGreen :
                System.Windows.Media.Brushes.Firebrick;
        }

        private void BtnBlockUser_Click(object sender, RoutedEventArgs e)
        {
            var selected = SelectedUser();
            if (selected == null)
                return;

            bool activate = !selected.IsActive;
            string action = activate ? "Разблокировать" : "Заблокировать";
            if (MessageBox.Show(action + " пользователя " + selected.Login + "?",
                "Управление пользователями", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                SaveUserChange(selected.UserID, account => account.IsActive = activate);
        }

        private void SaveUserChange(int userId, Action<Users> change)
        {
            if (!CurrentUser.IsAdmin || userId == CurrentUser.User.UserID)
                return;

            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    int adminId = CurrentUser.User.UserID;
                    if (!db.Users.Any(u => u.UserID == adminId && u.RoleID == 1 && u.IsActive))
                        throw new InvalidOperationException("У текущей записи нет доступа к управлению пользователями.");

                    var account = db.Users.Single(u => u.UserID == userId);
                    change(account);
                    db.SaveChanges();
                    transaction.Commit();
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить изменения: " + ex.GetBaseException().Message);
            }
        }

        private void StatisticButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin)
                SectionNavigation.ShowCard(this, new Carts.StatisticAdminPage(), "Статистика");
        }

        private sealed class UserRow
        {
            public int UserID { get; set; }
            public string Login { get; set; }
            public string Email { get; set; }
            public string RoleName { get; set; }
            public bool IsActive { get; set; }
            public string AccessLabel => IsActive ? "Разрешён" : "Заблокирован";
        }
    }
}
