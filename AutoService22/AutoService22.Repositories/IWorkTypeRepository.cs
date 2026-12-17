using System.Collections.Generic;
using AutoService22.Models;

namespace AutoService22.Repositories
{
    public interface IWorkTypeRepository
    {
        IReadOnlyList<WorkType> GetAll();
        WorkType GetById(int id);
        void Add(WorkType workType);
        void Update(WorkType workType);
        void Delete(int id);
    }
}