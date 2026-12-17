using System.Collections.Generic;
using AutoService22.Models;

namespace AutoService22.Repositories
{
    public class OrderRepositoryStub : IOrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();

        public IReadOnlyList<Order> GetAll() => _orders.AsReadOnly();

        public void Add(Order order) => _orders.Add(order);
    }
}