using System.Collections.Generic;
using System.Linq;
using AutoService22.Models;

namespace AutoService22.Repositories
{
    public class WorkTypeRepositoryStub : IWorkTypeRepository
    {
        private readonly List<WorkType> _workTypes = new List<WorkType>();

        public IReadOnlyList<WorkType> GetAll() => _workTypes.AsReadOnly();

        public WorkType GetById(int id) => _workTypes.FirstOrDefault(w => w.Id == id);

        public void Add(WorkType workType) => _workTypes.Add(workType);

        public void Update(WorkType workType)
        {
            var index = _workTypes.FindIndex(w => w.Id == workType.Id);
            if (index >= 0) _workTypes[index] = workType;
        }

        public void Delete(int id) => _workTypes.RemoveAll(w => w.Id == id);
    }
}