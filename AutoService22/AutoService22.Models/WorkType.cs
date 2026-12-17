using System;

namespace AutoService22.Models
{
    public class WorkType
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal StandardHours { get; private set; }
        public decimal Cost { get; private set; }

        private WorkType(int id, string name, decimal standardHours, decimal cost)
        {
            Id = id;
            Name = name;
            StandardHours = standardHours;
            Cost = cost;
        }

        public static WorkType Create(int id, string name, decimal standardHours, decimal cost)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Наименование работы не может быть пустым", nameof(name));

            if (standardHours <= 0)
                throw new ArgumentException("Нормо-часы должны быть больше нуля", nameof(standardHours));

            if (cost < 0)
                throw new ArgumentException("Стоимость не может быть отрицательной", nameof(cost));

            return new WorkType(id, name.Trim(), standardHours, cost);
        }
    }
}