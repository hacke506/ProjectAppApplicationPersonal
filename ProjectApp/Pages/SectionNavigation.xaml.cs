using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using ProjectApp.AuthPage;
using ProjectApp.Helpers;

namespace ProjectApp.Pages
{
    public partial class SectionNavigation : UserControl
    {
        private static readonly Brush SelectedBackground = new SolidColorBrush(Color.FromRgb(212, 229, 247));
        private static readonly Brush SelectedForeground = new SolidColorBrush(Color.FromRgb(22, 131, 206));

        public SectionNavigation()
        {
            InitializeComponent();
        }

        private void Navigation_Loaded(object sender, RoutedEventArgs e)
        {
            bool isStaff = CurrentUser.IsAdmin || CurrentUser.IsManager;
            CandidatesLink.Visibility = isStaff ? Visibility.Visible : Visibility.Collapsed;
            EmployeesLink.Visibility = CandidatesLink.Visibility;
            DepartmentsLink.Visibility = CandidatesLink.Visibility;
            ManagerLink.Visibility = CurrentUser.IsManager ? Visibility.Visible : Visibility.Collapsed;
            AdminLink.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

            var navigation = NavigationService.GetNavigationService(this);
            var current = navigation?.Content?.GetType().Name;
            BackLink.Visibility = current != nameof(HomePage) && navigation?.CanGoBack == true
                ? Visibility.Visible : Visibility.Collapsed;
            foreach (var child in Sections.Children)
            {
                if (child is Button button && Equals(button.Tag, current))
                {
                    button.Background = SelectedBackground;
                    button.Foreground = SelectedForeground;
                }
            }
        }

        private void Section_Click(object sender, RoutedEventArgs e)
        {
            var navigation = NavigationService.GetNavigationService(this);
            var section = (sender as Button)?.Tag as string;
            if (navigation == null || section == navigation.Content?.GetType().Name || CurrentUser.User == null)
                return;

            bool isStaff = CurrentUser.IsAdmin || CurrentUser.IsManager;
            switch (section)
            {
                case nameof(HomePage): navigation.Navigate(new HomePage()); break;
                case nameof(VacationPage): navigation.Navigate(new VacationPage()); break;
                case nameof(CandidatePage) when isStaff: navigation.Navigate(new CandidatePage()); break;
                case nameof(ApplicationPage): navigation.Navigate(new ApplicationPage()); break;
                case nameof(InterviewsPage): navigation.Navigate(new InterviewsPage()); break;
                case nameof(WorkerPage) when isStaff: navigation.Navigate(new WorkerPage()); break;
                case nameof(OtgelPage) when isStaff: navigation.Navigate(new OtgelPage()); break;
                case nameof(AbouthCompanyPage): navigation.Navigate(new AbouthCompanyPage()); break;
                case nameof(ProfilePage): navigation.Navigate(new ProfilePage()); break;
                case nameof(ManagerPanelPage) when CurrentUser.IsManager: navigation.Navigate(new ManagerPanelPage()); break;
                case nameof(AdminPanelPage) when CurrentUser.IsAdmin: navigation.Navigate(new AdminPanelPage()); break;
            }
        }

        internal static void ShowCard(DependencyObject source, Page page, string title)
        {
            var frame = new Frame
            {
                NavigationUIVisibility = NavigationUIVisibility.Hidden,
                Content = page
            };
            var close = new Button
            {
                Content = "Закрыть",
                IsCancel = true,
                HorizontalAlignment = HorizontalAlignment.Right,
                Padding = new Thickness(16, 5, 16, 5),
                Margin = new Thickness(12, 4, 12, 10)
            };
            DockPanel.SetDock(close, Dock.Bottom);
            var content = new DockPanel();
            content.Children.Add(close);
            content.Children.Add(frame);

            var dialog = new Window
            {
                Title = title,
                Owner = Window.GetWindow(source),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 780,
                Height = 550,
                MinWidth = 520,
                MinHeight = 360,
                ShowInTaskbar = false,
                Content = content
            };
            dialog.ShowDialog();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var navigation = NavigationService.GetNavigationService(this);
            if (navigation?.CanGoBack == true && !(navigation.Content is HomePage))
                navigation.GoBack();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var navigation = NavigationService.GetNavigationService(this);
            if (navigation == null || MessageBox.Show("Выйти из учётной записи?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            CurrentUser.Clear();
            if (navigation.Navigate(new LoginPage()))
                while (navigation.CanGoBack)
                    navigation.RemoveBackEntry();
        }
    }
}
