using System;
using Domain.Models;

namespace Service.Services.Interfaces;

public interface IEducationService
{
    Task CreateAsync(Education education);
    void Update(Education education);
    void Delete(Education education);
    Task<List<Education>> GetAllAsync();
    Task<Education?> GetByIdAsync(int id);
    Task<List<Education>> SearchAsync(string name);
    Task<List<Education>> GetAllWithGroupsAsync();
    Task<List<Education>> SortWithCreateDateAsync(bool descending = false); 
}
