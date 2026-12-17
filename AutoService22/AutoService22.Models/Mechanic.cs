using System;

namespace AutoService22.Models
{
    public class Mechanic
    {
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string Qualification { get; private set; }
        public int ExperienceYears { get; private set; }

        private Mechanic(int id, string fullName, string qualification, int experienceYears)
        {
            Id = id;
            FullName = fullName;
            Qualification = qualification;
            ExperienceYears = experienceYears;
        }

        public static Mechanic Create(int id, string fullName, string qualification, int experienceYears)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО механика не может быть пустым", nameof(fullName));

            if (string.IsNullOrWhiteSpace(qualification))
                throw new ArgumentException("Квалификация не может быть пустой", nameof(qualification));

            if (experienceYears < 0)
                throw new ArgumentException("Стаж не может быть отрицательным", nameof(experienceYears));

            return new Mechanic(id, fullName.Trim(), qualification.Trim(), experienceYears);
        }
    }
}