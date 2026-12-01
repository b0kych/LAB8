using System;

namespace DeveloperTeam
{
    public class Developer
    {
        public string FullName { get; }
        public Qualification Qualification { get; }
        public bool IsBusy { get; internal set; }

        public Developer(string fullName, Qualification qualification,
                         bool isBusy = false)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException(
                    "Введите имя разработчика.");
            if (!Enum.IsDefined(typeof(Qualification), qualification))
                throw new ArgumentOutOfRangeException(
                    nameof(qualification));

            FullName = fullName.Trim();
            Qualification = qualification;
            IsBusy = isBusy;
        }
    }
}
