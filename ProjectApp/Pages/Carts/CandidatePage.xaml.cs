using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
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
    /// <summary>
    /// Логика взаимодействия для CandidatePage.xaml
    /// </summary>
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

        /// <summary>
        /// Загружает всех кандидатов из БД
        /// </summary>
        private void LoadCandidates()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    allCandidates = (from c in db.Candidates
                                    select new CandidateViewModel
                                    {
                                        CandidateID = c.CandidateID,
                                        FirstName = c.FirstName,
                                        LastName = c.LastName,
                                        Phone = c.Phone,
                                        Email = c.Users != null ? c.Users.Email : "",
                                        Experience = c.Experience
                                    }).ToList();
                }

                CandidatesDataGrid.ItemsSource = allCandidates;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке кандидатов: " + ex.Message);
            }
        }

        /// <summary>
        /// Поиск кандидатов по имени/фамилии
        /// </summary>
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

        /// <summary>
        /// Кнопка Редактировать - открывает окно редактирования
        /// </summary>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int candidateID = (int)(sender as Button).Tag;
                var candidate = allCandidates.FirstOrDefault(c => c.CandidateID == candidateID);

                if (candidate == null) return;

                // Создаём окно редактирования
                var editWindow = new Windows.EditCandidateWindow(candidateID);
                if (editWindow.ShowDialog() == true)
                {
                    // Перезагружаем список после редактирования
                    LoadCandidates();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии редактирования: " + ex.Message);
            }
        }

        /// <summary>
        /// Кнопка Удалить - с подтверждением MessageBox
        /// </summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int candidateID = (int)(sender as Button).Tag;
                var candidate = allCandidates.FirstOrDefault(c => c.CandidateID == candidateID);

                if (candidate == null) return;

                // Подтверждение удаления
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
                        var candToDelete = db.Candidates.FirstOrDefault(c => c.CandidateID == candidateID);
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
            MessageBox.Show("Новый кандидат создаёт профиль при регистрации. Для изменения существующего профиля используйте кнопку «Редактировать».",
                "Добавление кандидата",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            LoadCandidates();
        }
    }

    /// <summary>
    /// ViewModel для отображения кандидата в таблице
    /// </summary>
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

