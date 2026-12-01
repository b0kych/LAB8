using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace DeveloperTeam
{
    internal static class Program
    {
        private static readonly CultureInfo Russian =
            CultureInfo.GetCultureInfo("ru-RU");

        private static readonly Manager Manager = new Manager();

        private static readonly List<Developer> Developers =
            new List<Developer>
            {
                new Developer("Ковальчук Андрей", Qualification.Senior),
                new Developer("Жук Елена", Qualification.Middle, true),
                new Developer("Савицкий Денис", Qualification.Middle),
                new Developer("Позняк Марина", Qualification.Middle),
                new Developer("Лукашевич Олег", Qualification.Junior),
                new Developer("Бондарь Ирина",
                    Qualification.Senior, true)
            };

        private static readonly Dictionary<int, Project> Projects =
            new Dictionary<int, Project>();

        private static void Main()
        {
            Console.InputEncoding = new UTF8Encoding(false);
            Console.OutputEncoding = new UTF8Encoding(false);
            try
            {
                RunMenu();
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Ввод завершён.");
            }
        }

        private static void RunMenu()
        {
            int choice;
            do
            {
                Console.WriteLine();
                Console.WriteLine("Команда разработчиков");
                Console.WriteLine("1 - Подать ТЗ и оформить проект");
                Console.WriteLine("2 - Просмотреть проект и счёт");
                Console.WriteLine("3 - Оплатить счёт");
                Console.WriteLine("4 - Отметить часы");
                Console.WriteLine("5 - Показать разработчиков");
                Console.WriteLine("6 - Закрыть проект");
                Console.WriteLine("0 - Выход");
                choice = ReadNumber("Ваш выбор: ", 0, 6);
                try
                {
                    switch (choice)
                    {
                        case 1: CreateProject(); break;
                        case 2: ShowProject(); break;
                        case 3: PayInvoice(); break;
                        case 4: LogHours(); break;
                        case 5: ShowDevelopers(); break;
                        case 6: CloseProject(); break;
                    }
                }
                catch (InvalidOperationException error)
                {
                    Console.WriteLine(error.Message);
                }
            } while (choice != 0);
        }

        private static void CreateProject()
        {
            int number = ReadNumber("Номер ТЗ: ", 1);
            if (Projects.ContainsKey(number))
            {
                Console.WriteLine("У этого ТЗ уже есть проект.");
                return;
            }

            var task = new TechnicalTask(number,
                ReadText("Заказчик: "), ReadText("Название проекта: "));
            int count = ReadNumber("Количество работ: ", 1);
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("Работа " + (i + 1));
                string name = ReadText("Название работы: ");
                Console.WriteLine(
                    "1 - младший, 2 - средний, 3 - старший");
                int level = ReadNumber("Квалификация: ", 1, 3);
                Qualification qualification = Qualification.Junior;
                if (level == 2)
                    qualification = Qualification.Middle;
                else if (level == 3)
                    qualification = Qualification.Senior;
                int people = ReadNumber("Число разработчиков: ", 1);
                int hours = ReadNumber("Плановые часы на одного: ", 1);
                task.AddWork(new WorkItem(name, qualification, people,
                    hours));
            }

            // Сохраняем проект после полного подбора команды.
            Project project = Manager.CreateProject(task, Developers);
            Projects.Add(number, project);
            Console.WriteLine("Проект по ТЗ № {0} оформлен.", number);
            Console.WriteLine("Выставлен счёт на {0} руб.",
                Money(project.Invoice.Amount));
        }

        private static void ShowProject()
        {
            Project project = ReadProject();
            Console.WriteLine("Проект: " + project.Task.ProjectName);
            Console.WriteLine("Заказчик: " + project.Task.Customer);
            Console.WriteLine(project.IsClosed
                ? "Состояние: закрыт"
                : "Состояние: в работе");
            foreach (WorkItem work in project.Task.Works)
            {
                Console.WriteLine("Работа: " + work.Name);
                var assigned = project.GetDevelopers(work);
                foreach (Developer developer in assigned)
                    Console.WriteLine("  " + developer.FullName);
            }

            Console.WriteLine("Счёт: {0} руб., {1}",
                Money(project.Invoice.Amount),
                project.Invoice.IsPaid ? "оплачен" : "не оплачен");
            foreach (TimeEntry entry in project.TimeEntries)
            {
                Console.WriteLine("{0:dd.MM.yyyy}  {1}  {2} ч",
                    entry.Date, entry.Developer.FullName, entry.Hours);
            }
            Console.WriteLine("Фактические часы: {0}",
                project.TotalHours);
        }

        private static void PayInvoice()
        {
            Project project = ReadProject();
            if (project.Invoice.IsPaid)
            {
                Console.WriteLine("Счёт уже оплачен.");
                return;
            }

            project.Invoice.Pay();
            Console.WriteLine("Счёт оплачен.");
        }

        private static void LogHours()
        {
            Project project = ReadProject();
            if (project.IsClosed)
                throw new InvalidOperationException("Проект закрыт.");

            // В списке выбора только исполнители этого проекта.
            var assigned = new List<Developer>();
            foreach (WorkItem work in project.Task.Works)
                assigned.AddRange(project.GetDevelopers(work));
            for (int i = 0; i < assigned.Count; i++)
                Console.WriteLine("{0} - {1}",
                    i + 1, assigned[i].FullName);

            int choice = ReadNumber("Разработчик: ", 1, assigned.Count);
            DateTime date = ReadDate();
            int hours = ReadNumber("Количество часов: ", 1, 12);
            project.LogHours(assigned[choice - 1], date, hours);
            Console.WriteLine("Часы записаны. Всего по проекту: {0}.",
                project.TotalHours);
        }

        private static void ShowDevelopers()
        {
            foreach (Developer developer in Developers)
            {
                Console.WriteLine("{0} ({1}) - {2}", developer.FullName,
                    LevelName(developer.Qualification),
                    developer.IsBusy ? "занят" : "свободен");
            }
        }

        private static void CloseProject()
        {
            Project project = ReadProject();
            if (project.IsClosed)
            {
                Console.WriteLine("Проект уже закрыт.");
                return;
            }

            project.Close();
            Console.WriteLine(
                "Проект закрыт. Разработчики освобождены.");
        }

        private static Project ReadProject()
        {
            if (Projects.Count == 0)
                throw new InvalidOperationException(
                    "Проектов пока нет.");
            int number = ReadNumber("Номер ТЗ: ", 1);
            Project project;
            if (!Projects.TryGetValue(number, out project))
                throw new InvalidOperationException(
                    "Проект не найден.");
            return project;
        }

        private static string LevelName(Qualification level)
        {
            switch (level)
            {
                case Qualification.Junior: return "младший";
                case Qualification.Middle: return "средний";
                default: return "старший";
            }
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("N2", Russian);
        }

        private static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            string value = Console.ReadLine();
            if (value == null)
                throw new EndOfStreamException();
            return value.Trim();
        }

        private static string ReadText(string prompt)
        {
            while (true)
            {
                string value = ReadLine(prompt);
                if (value.Length > 0)
                    return value;
                Console.WriteLine("Введите непустую строку.");
            }
        }

        private static int ReadNumber(string prompt, int min,
            int max = int.MaxValue)
        {
            while (true)
            {
                int value;
                if (int.TryParse(ReadLine(prompt), out value) &&
                    value >= min && value <= max)
                    return value;
                Console.WriteLine("Введите целое число от {0} до {1}.",
                    min, max);
            }
        }

        private static DateTime ReadDate()
        {
            while (true)
            {
                DateTime date;
                string input = ReadLine("Дата (дд.мм.гггг): ");
                if (DateTime.TryParseExact(input,
                    "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out date))
                    return date;
                Console.WriteLine("Введите дату в формате дд.мм.гггг.");
            }
        }
    }
}
