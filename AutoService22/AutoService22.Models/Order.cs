using System;

namespace AutoService22.Models
{
    public class Order
    {
        public int Id { get; private set; }
        public int MechanicId { get; private set; }
        public int WorkTypeId { get; private set; }
        public DateTime OrderDate { get; private set; }
        public decimal Cost { get; private set; }

        private Order(int id, int mechanicId, int workTypeId, DateTime orderDate, decimal cost)
        {
            Id = id;
            MechanicId = mechanicId;
            WorkTypeId = workTypeId;
            OrderDate = orderDate;
            Cost = cost;
        }

        public static Order Create(int id, int mechanicId, int workTypeId, DateTime orderDate, decimal cost)
        {
            if (mechanicId <= 0)
                throw new ArgumentException("Идентификатор механика должен быть положительным", nameof(mechanicId));

            if (workTypeId <= 0)
                throw new ArgumentException("Идентификатор вида работы должен быть положительным", nameof(workTypeId));

            if (cost < 0)
                throw new ArgumentException("Стоимость заказа не может быть отрицательной", nameof(cost));

            return new Order(id, mechanicId, workTypeId, orderDate, cost);
        }
    }
}