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

            var current = NavigationService.GetNavigationService(this)?.Content?.GetType().Name;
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
                case nameof(ApplicationPage):
                    if (isStaff)
                    {
                        var dialog = new Window
                        {
                            Title = "Заявки на вакансии",
                            Owner = Window.GetWindow(this),
                            WindowStartupLocation = WindowStartupLocation.CenterOwner,
                            Width = 1000, Height = 670, MinWidth = 720, MinHeight = 440,
                            ShowInTaskbar = false,
                            Content = new Frame
                            {
                                NavigationUIVisibility = NavigationUIVisibility.Hidden,
                                Content = new Carts.JobApplicationPage()
                            }
                        };
                        dialog.ShowDialog();
                    }
                    else
                    {
                        navigation.Navigate(new ApplicationPage());
                    }
                    break;
                case nameof(InterviewsPage): navigation.Navigate(new InterviewsPage()); break;
                case nameof(WorkerPage) when isStaff: navigation.Navigate(new WorkerPage()); break;
                case nameof(OtgelPage) when isStaff: navigation.Navigate(new OtgelPage()); break;
                case nameof(ProfilePage): navigation.Navigate(new ProfilePage()); break;
                case nameof(ManagerPanelPage) when CurrentUser.IsManager: navigation.Navigate(new ManagerPanelPage()); break;
                case nameof(AdminPanelPage) when CurrentUser.IsAdmin: navigation.Navigate(new AdminPanelPage()); break;
            }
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
