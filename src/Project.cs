using System;
using System.Collections.Generic;

namespace DeveloperTeam
{
    public class Project
    {
        private readonly
            Dictionary<WorkItem, IReadOnlyList<Developer>>
            assignments;
        private readonly List<TimeEntry> entries =
            new List<TimeEntry>();

        public TechnicalTask Task { get; }
        public Invoice Invoice { get; }
        public bool IsClosed { get; private set; }
        public int TotalHours { get; private set; }
        public IReadOnlyList<TimeEntry> TimeEntries =>
            entries.AsReadOnly();

        internal Project(TechnicalTask task,
            Dictionary<WorkItem, IReadOnlyList<Developer>> teams)
        {
            Task = task;
            assignments = teams;
            decimal total = 0m;
            foreach (WorkItem work in task.Works)
                total += work.PlannedCost;

            Invoice = new Invoice(total);

            // Менеджер передаёт сюда только полный набор назначений.
            foreach (var team in assignments.Values)
                foreach (Developer developer in team)
                    developer.IsBusy = true;
            Task.Submit();
        }

        public IReadOnlyList<Developer> GetDevelopers(WorkItem work)
        {
            IReadOnlyList<Developer> team;
            if (work == null ||
                !assignments.TryGetValue(work, out team))
                throw new ArgumentException(
                    "Работа не входит в проект.", nameof(work));
            return team;
        }

        public void LogHours(Developer developer, DateTime date,
                             int hours)
        {
            if (IsClosed)
                throw new InvalidOperationException(
                    "Проект уже закрыт.");
            if (!IsAssigned(developer))
                throw new ArgumentException(
                    "Разработчик не назначен на проект.");
            if (hours < 1 || hours > 12)
                throw new ArgumentOutOfRangeException(
                    nameof(hours), "Введите от 1 до 12 часов.");

            int dayHours = hours;
            foreach (TimeEntry entry in entries)
            {
                if (entry.Developer == developer &&
                    entry.Date == date.Date)
                    dayHours += entry.Hours;
            }
            if (dayHours > 12)
                throw new InvalidOperationException(
                    "Нельзя записать больше 12 часов за день.");

            entries.Add(new TimeEntry(developer, date, hours));
            TotalHours += hours;
        }

        private bool IsAssigned(Developer developer)
        {
            foreach (var team in assignments.Values)
                foreach (Developer member in team)
                    if (member == developer)
                        return true;
            return false;
        }

        public void Close()
        {
            if (IsClosed)
                return;

            foreach (var team in assignments.Values)
                foreach (Developer developer in team)
                    developer.IsBusy = false;
            IsClosed = true;
        }
    }
}
