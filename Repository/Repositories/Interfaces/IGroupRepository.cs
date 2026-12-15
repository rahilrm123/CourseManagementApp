using System;
using Domain.Models;

namespace Repository.Repositories.Interfaces;
public interface IGroupRepository : IBaseRepository<Group>
{
    Task<List<Group>> SearchAsync(string name);
    Task<List<Group>> FilterByEducationNameAsync(string educationName);
    Task<List<Group>> GetAllWithEducationIdAsync(int educationId);
    Task<List<Group>> SortWithCapacityAsync(bool descending = false);
}
