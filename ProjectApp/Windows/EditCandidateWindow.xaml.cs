using System;
using System.Linq;
using System.Windows;
using ProjectApp.Helpers;

namespace ProjectApp.Windows
{
    public partial class EditCandidateWindow : Window
    {
        private int candidateID;

        public EditCandidateWindow(int candID)
        {
            InitializeComponent();
            candidateID = candID;
            Loaded += (sender, args) => LoadCandidateData();
        }

        private void LoadCandidateData()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var candidate = db.Candidates.FirstOrDefault(c => c.CandidateID == candidateID && c.Users.RoleID == 3);
                    if (candidate == null)
                    {
                        MessageBox.Show("Кандидат не найден.");
                        this.Close();
                        return;
                    }

                    TxtFirstName.Text = candidate.FirstName ?? "";
                    TxtLastName.Text = candidate.LastName ?? "";
                    TxtPhone.Text = candidate.Phone ?? "";
                    TxtExperience.Text = candidate.Experience?.ToString() ?? "";

                    if (candidate.Users != null)
                    {
                        TxtEmail.Text = candidate.Users.Email ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                return;

            try
            {
                string firstName = TxtFirstName.Text.Trim();
                string lastName = TxtLastName.Text.Trim();
                string phone = TxtPhone.Text.Trim();
                string expText = TxtExperience.Text.Trim();

                if (string.IsNullOrEmpty(firstName))
                {
                    MessageBox.Show("Заполните имя.");
                    return;
                }

                int? experience = null;
                if (!string.IsNullOrEmpty(expText))
                {
                    int exp;
                    if (!int.TryParse(expText, out exp) || exp < 0)
                    {
                        MessageBox.Show("Укажите корректное количество лет опыта.", "Проверка данных",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    experience = exp;
                }

                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var candidate = db.Candidates.FirstOrDefault(c => c.CandidateID == candidateID && c.Users.RoleID == 3);
                    if (candidate != null)
                    {
                        candidate.FirstName = firstName;
                        candidate.LastName = string.IsNullOrWhiteSpace(lastName) ? null : lastName;
                        candidate.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
                        candidate.Experience = experience;

                        db.SaveChanges();
                        MessageBox.Show("Данные кандидата успешно обновлены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

    }
}
