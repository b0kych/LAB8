using System;
using System.Collections.Generic;

namespace DeveloperTeam
{
    public class Manager
    {
        public Project CreateProject(TechnicalTask task,
            IEnumerable<Developer> developers)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));
            if (developers == null)
                throw new ArgumentNullException(nameof(developers));
            if (task.IsSubmitted)
                throw new InvalidOperationException(
                    "По этому ТЗ уже создан проект.");
            if (task.Works.Count == 0)
                throw new InvalidOperationException(
                    "В ТЗ нет работ.");

            var free = new List<Developer>();
            foreach (Developer developer in developers)
            {
                if (developer == null)
                    throw new ArgumentException(
                        "В списке есть пустая запись.");
                if (!developer.IsBusy && !free.Contains(developer))
                    free.Add(developer);
            }

            var assignments =
                new Dictionary<WorkItem, IReadOnlyList<Developer>>();

            // Сначала подбираем команду для каждой работы.
            foreach (WorkItem work in task.Works)
            {
                var team = new List<Developer>();
                for (int i = 0; i < free.Count &&
                                team.Count < work.DeveloperCount; )
                {
                    if (free[i].Qualification != work.Qualification)
                    {
                        i++;
                        continue;
                    }
                    team.Add(free[i]);
                    free.RemoveAt(i);
                }

                if (team.Count < work.DeveloperCount)
                    throw new InvalidOperationException(
                        "Не хватает свободных разработчиков " +
                        "для работы: " + work.Name + ".");
                assignments.Add(work, team.AsReadOnly());
            }

            return new Project(task, assignments);
        }
    }
}
