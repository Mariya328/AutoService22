using System.Collections.Generic;
using System.Linq;
using AutoService22.Models;

namespace AutoService22.Repositories
{
    public class MechanicRepositoryStub : IMechanicRepository
    {
        private readonly List<Mechanic> _mechanics = new List<Mechanic>();

        public IReadOnlyList<Mechanic> GetAll() => _mechanics.AsReadOnly();

        public Mechanic GetById(int id) => _mechanics.FirstOrDefault(m => m.Id == id);

        public void Add(Mechanic mechanic) => _mechanics.Add(mechanic);

        public void Update(Mechanic mechanic)
        {
            var index = _mechanics.FindIndex(m => m.Id == mechanic.Id);
            if (index >= 0) _mechanics[index] = mechanic;
        }

        public void Delete(int id) => _mechanics.RemoveAll(m => m.Id == id);
    }
}