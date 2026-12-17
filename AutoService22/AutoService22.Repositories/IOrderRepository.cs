using System.Collections.Generic;
using AutoService22.Models;

namespace AutoService22.Repositories
{
    public interface IOrderRepository
    {
        IReadOnlyList<Order> GetAll();
        void Add(Order order);
    }
}