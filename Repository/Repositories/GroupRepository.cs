using System;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories;

public class GroupRepository : BaseRepository<Group>, IGroupRepository
{
    public GroupRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Group>> FilterByEducationNameAsync(string educationName)
    {
        if (string.IsNullOrWhiteSpace(educationName))
        {
            return await GetAllAsync();
        }
        string normalizedEducationName = educationName.Trim().ToLower();
        return await _dbSet.Include(g => g.Education).Where(g => g.Education.Name.ToLower().Contains(normalizedEducationName)).OrderBy(g =>g.Id).ToListAsync();
    }

    public async Task<List<Group>> GetAllWithEducationIdAsync(int educationId)
    {
        return await _dbSet.Include(g => g.Education).Where(g => g.Education.Id == educationId).OrderBy(g => g.Id).ToListAsync();
    }

    public async Task<List<Group>> SearchAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return await GetAllAsync();
        }
        string normalizedName = name.Trim().ToLower();
        return await _dbSet.Where(g =>g.Name.ToLower().Contains(normalizedName)).OrderBy(g => g.Id).ToListAsync();
    }

    public async Task<List<Group>> SortWithCapacityAsync(bool descending = false)
    {
        return descending ? await _dbSet.OrderBy(g => g.Capacity).ToListAsync()
        : await _dbSet.OrderByDescending(g => g.Capacity).ToListAsync();
    }
}
