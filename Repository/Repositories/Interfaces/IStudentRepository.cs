using System;
using Domain.Models;

namespace Repository.Repositories.Interfaces;
// Search 3
// GetAllWithGroupsAndEducations 4
// AddExistStudentToGroup
public interface IStudentRepository : IBaseRepository<Student>
{
    Task<List<Student>> SearchAsync(string name);
    Task<List<Student>> GetAllWithGroupsAndEducationsAsync();
    Task<bool> AddExistStudentToGroupAsync(int studentId,int groupId);
}
