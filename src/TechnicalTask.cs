using System;
using System.Collections.Generic;

namespace DeveloperTeam
{
    public class TechnicalTask
    {
        private readonly List<WorkItem> works = new List<WorkItem>();

        public int Number { get; }
        public string Customer { get; }
        public string ProjectName { get; }
        public IReadOnlyList<WorkItem> Works => works.AsReadOnly();
        internal bool IsSubmitted { get; private set; }

        public TechnicalTask(int number, string customer,
                             string projectName)
        {
            if (number < 1)
                throw new ArgumentOutOfRangeException(nameof(number));
            if (string.IsNullOrWhiteSpace(customer) ||
                string.IsNullOrWhiteSpace(projectName))
                throw new ArgumentException(
                    "Введите заказчика и название проекта.");

            Number = number;
            Customer = customer.Trim();
            ProjectName = projectName.Trim();
        }

        public void AddWork(WorkItem work)
        {
            if (IsSubmitted)
                throw new InvalidOperationException(
                    "По этому ТЗ уже создан проект.");
            if (work == null)
                throw new ArgumentNullException(nameof(work));
            if (works.Contains(work))
                throw new ArgumentException(
                    "Эта работа уже есть в ТЗ.");

            works.Add(work);
        }

        // После выпуска счёта перечень работ фиксируется.
        internal void Submit()
        {
            IsSubmitted = true;
        }
    }
}
