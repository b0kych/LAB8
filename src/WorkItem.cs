using System;

namespace DeveloperTeam
{
    public class WorkItem
    {
        public string Name { get; }
        public Qualification Qualification { get; }
        public int DeveloperCount { get; }
        public int PlannedHours { get; }
        public decimal PlannedCost { get; }

        public WorkItem(string name, Qualification qualification,
                        int developerCount, int plannedHours)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Введите название работы.");
            if (developerCount < 1 || plannedHours < 1)
                throw new ArgumentException(
                    "Число людей и часов должно быть больше нуля.");

            Name = name.Trim();
            Qualification = qualification;
            DeveloperCount = developerCount;
            PlannedHours = plannedHours;

            // Ставка относится к одному часу одного разработчика.
            PlannedCost = (decimal)developerCount * plannedHours
                          * GetRate(qualification);
        }

        private static decimal GetRate(Qualification qualification)
        {
            switch (qualification)
            {
                case Qualification.Junior: return 20m;
                case Qualification.Middle: return 35m;
                case Qualification.Senior: return 55m;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(qualification));
            }
        }
    }
}
