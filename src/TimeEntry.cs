using System;

namespace DeveloperTeam
{
    public class TimeEntry
    {
        public Developer Developer { get; }
        public DateTime Date { get; }
        public int Hours { get; }

        internal TimeEntry(Developer developer, DateTime date,
                           int hours)
        {
            Developer = developer;
            Date = date.Date;
            Hours = hours;
        }
    }
}
