using System;
using Domain.Models;

namespace Repository.Repositories.Interfaces;
public interface IGroupRepository : IBaseRepository<Group>
{
    Task<List<Group>> SearchAsync(string name);
    Task<List<Group>> FilterByEducationNameAsync(string educationName);
    Task<List<Group>> GetAllWithEducationId(int educationId);
    Task<List<Group>> SortWithCapacity(bool descending = false);
}
