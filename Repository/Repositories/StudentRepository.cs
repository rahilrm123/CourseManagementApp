using System;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories;

public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> AddExistStudentToGroupAsync(int studentId, int groupId)
    {
        bool studentExists = await _dbSet.AnyAsync(s =>s.Id == studentId);
        bool groupExists = await _context.Set<Group>().AnyAsync(g => g.Id == groupId);
        if (!studentExists || !groupExists)
        {
            return false;
        }
        DbSet<StudentGroup> studentGroups = _context.Set<StudentGroup>();

        bool alreadyInGroup = await studentGroups.AnyAsync(sg => sg.StudentId == studentId && sg.GroupId == groupId);
        if (alreadyInGroup)
        {
            return false;
        }
        var studentGroup = new StudentGroup
        {
            StudentId = studentId,
            GroupId = groupId,
            CreatedDate = DateTime.UtcNow
        };
        await studentGroups.AddAsync(studentGroup);
        return true;

    }

    public async Task<List<Student>> GetAllWithGroupsAndEducationsAsync()
    {
        return await _dbSet.Include(s =>s.StudentGroups).ThenInclude(st =>st.Group).ThenInclude(g =>g.Education).OrderBy(s => s.Id).ToListAsync();
    }

    public async Task<List<Student>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetAllAsync();
        }
        string normalizedQuery = query.Trim().ToLower();
        return await _dbSet.Where(s => s.FullName.ToLower().Contains(normalizedQuery) || s.Email.Contains(normalizedQuery)).OrderBy(s => s.Id).ToListAsync();
    }
}
