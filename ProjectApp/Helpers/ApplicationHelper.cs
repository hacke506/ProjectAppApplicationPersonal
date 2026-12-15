using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectApp.Helpers
{
    /// <summary>
    /// Вспомогательный класс для работы с заявками (Applications) с валидацией и обработкой исключений
    /// </summary>
    public class ApplicationHelper
    {
        /// <summary>
        /// Создаёт новую заявку со всеми проверками
        /// </summary>
        public static bool CreateApplication(Applications application)
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    // Проверяем существование кандидата
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    var candidate = db.Candidates.FirstOrDefault(c => c.CandidateID == application.CandidateID);
                    if (candidate == null)
                    {
                        throw new Exception("Кандидат не найден в системе.");
                    }

                    // Проверяем существование вакансии
                    var vacancy = db.Vacancies.FirstOrDefault(v => v.VacancyID == application.VacancyID && v.Status == "Открыта");
                    if (vacancy == null)
                    {
                        throw new Exception("Вакансия не найдена в системе.");
                    }

                    // Проверяем, нет ли уже заявки от этого кандидата на эту вакансию
                    var existingApplication = db.Applications.FirstOrDefault(
                        a => a.CandidateID == application.CandidateID &&
                             (a.Status == "На рассмотрении" || a.Status == "Ожидает записи" ||
                              a.Status == "Собеседование" || a.Status == "Ответы отправлены"));
                    if (existingApplication != null)
                    {
                        throw new Exception("У вас уже есть активная заявка.");
                    }

                    // Создаём новую заявку
                    application.ApplicationDate = DateTime.Now;
                    application.Status = "На рассмотрении";
                    db.Applications.Add(application);
                    db.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    "Ошибка при создании заявки: " + ex.Message,
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Оформляет кандидата на работу по заявке в одной транзакции.
        /// Должность и отдел остаются связанными с вакансией через заявку.
        /// </summary>
        public static bool HireApplication(int applicationID, DateTime hireDate, decimal salary, string contractNumber)
        {
            try
            {
                if (!CurrentUser.IsAdmin && !CurrentUser.IsManager)
                    throw new InvalidOperationException("Оформлять сотрудников может менеджер или администратор.");

                contractNumber = (contractNumber ?? string.Empty).Trim();
                if (applicationID <= 0)
                    throw new ArgumentException("Некорректный номер заявки.");
                if (hireDate.Date > DateTime.Today)
                    throw new ArgumentException("Дата выхода не может быть позже сегодняшнего дня.");
                if (salary < 0 || salary > 99999999.99m)
                    throw new ArgumentException("Укажите корректный оклад.");
                if (string.IsNullOrWhiteSpace(contractNumber) || contractNumber.Length > 50)
                    throw new ArgumentException("Укажите номер договора длиной не более 50 символов.");

                using (var db = new DatabaseApplicationPersonalEntities())
                using (var transaction = db.Database.BeginTransaction())
                {
                    var application = db.Applications.FirstOrDefault(a => a.ApplicationID == applicationID);

                    if (application == null)
                        throw new InvalidOperationException("Заявка не найдена.");
                    if (application.Status != "Ответы отправлены" && application.Status != "Принят")
                        throw new InvalidOperationException("Оформление доступно после получения ответов кандидата.");
                    if (db.Employees.Any(employee => employee.ApplicationID == applicationID))
                        throw new InvalidOperationException("По этой заявке сотрудник уже оформлен.");

                    db.Employees.Add(new Employees
                    {
                        ApplicationID = application.ApplicationID,
                        HireDate = hireDate.Date,
                        ContractNumber = contractNumber,
                        Salary = salary
                    });
                    application.Status = "Принят";
                    db.SaveChanges();
                    transaction.Commit();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    "Ошибка при оформлении сотрудника: " + ex.Message,
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Получает все заявки в виде модели представления
        /// </summary>
        public static List<ApplicationViewModel> GetAllApplications()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    db.Database.ExecuteSqlCommand("EXEC dbo.ExpireUnscheduledApplications");
                    var result = (from a in db.Applications
                                 join c in db.Candidates on a.CandidateID equals c.CandidateID
                                 join v in db.Vacancies on a.VacancyID equals v.VacancyID
                                 orderby a.ApplicationDate descending
                                 select new ApplicationViewModel
                                 {
                                     ApplicationID = a.ApplicationID,
                                     CandidateID = a.CandidateID,
                                     VacancyID = a.VacancyID,
                                     CandidateName = (a.FirstName ?? c.FirstName) + " " + (a.LastName ?? c.LastName ?? ""),
                                     VacancyName = v.Position,
                                     DepartmentName = v.Departments != null ? v.Departments.DepartmentName : "Не указан",
                                     ApplicationDate = a.ApplicationDate,
                                     Status = a.Status
                                 }).ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    "Ошибка при загрузке заявок: " + ex.Message,
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return new List<ApplicationViewModel>();
            }
        }

        /// <summary>
        /// Обновляет статус заявки
        /// </summary>
        public static bool UpdateApplicationStatus(int applicationID, string newStatus)
        {
            try
            {
                // Список допустимых статусов
                var allowedStatuses = new[] { "На рассмотрении", "Принят", "Отказано", "Собеседование" };

                if (!allowedStatuses.Contains(newStatus))
                {
                    throw new Exception("Недопустимый статус: " + newStatus);
                }

                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var application = db.Applications.FirstOrDefault(a => a.ApplicationID == applicationID);
                    if (application == null)
                    {
                        throw new Exception("Заявка не найдена.");
                    }

                    application.Status = newStatus;
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    "Ошибка при обновлении статуса: " + ex.Message,
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Удаляет заявку
        /// </summary>
        public static bool DeleteApplication(int applicationID)
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var application = db.Applications.FirstOrDefault(a => a.ApplicationID == applicationID);
                    if (application == null)
                    {
                        throw new Exception("Заявка не найдена.");
                    }

                    db.Applications.Remove(application);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    "Ошибка при удалении заявки: " + ex.Message,
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Получает все вакансии для заполнения ComboBox при подаче заявки
        /// </summary>
        public static List<VacancyViewModel> GetAvailableVacancies()
        {
            try
            {
                using (var db = new DatabaseApplicationPersonalEntities())
                {
                    var result = db.Vacancies
                        .Where(v => v.Status == "Открыта")
                        .Select(v => new VacancyViewModel
                        {
                            VacancyID = v.VacancyID,
                            Position = v.Position,
                            Department = v.Departments != null ? v.Departments.DepartmentName ?? "Не указано" : "Не указано"
                        })
                        .OrderBy(v => v.Position)
                        .ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    "Ошибка при загрузке вакансий: " + ex.Message,
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return new List<VacancyViewModel>();
            }
        }
    }

    /// <summary>
    /// ViewModel для отображения заявки в списке
    /// </summary>
    public class ApplicationViewModel
    {
        public int ApplicationID { get; set; }
        public int CandidateID { get; set; }
        public int VacancyID { get; set; }
        public string CandidateName { get; set; }
        public string VacancyName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string Status { get; set; }
    }

    /// <summary>
    /// ViewModel для отображения вакансии в ComboBox
    /// </summary>
    public class VacancyViewModel
    {
        public int VacancyID { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }

        public override string ToString()
        {
            return Position + " (" + Department + ")";
        }
    }
}
