using System.Collections.Generic;
using AutoService22.Models;

namespace AutoService22.Repositories
{
    public interface IMechanicRepository
    {
        IReadOnlyList<Mechanic> GetAll();
        Mechanic GetById(int id);
        void Add(Mechanic mechanic);
        void Update(Mechanic mechanic);
        void Delete(int id);
    }
}