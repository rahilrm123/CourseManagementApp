using System;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories;

public class EducationRepository : BaseRepository<Education>, IEducationRepository
{
    public EducationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Education>> GetAllWithGroupsAsync()
    {
        return await _dbSet.Include(e =>e.Groups).OrderBy(e => e.Id).ToListAsync();
    }

    public async Task<List<Education>> SearchAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return await GetAllAsync();
        }
        string normalizedName = name.Trim().ToLower();
        return await _dbSet.Where(e => e.Name.Trim().ToLower().Contains(normalizedName)).OrderBy(e => e.Id).ToListAsync();
    }

    public async Task<List<Education>> SortWithCreateDateAsync(bool descending = false)
    {
        return descending ? await _dbSet.OrderBy(e => e.CreatedDate).ToListAsync()
        : await _dbSet.OrderByDescending(e => e.CreatedDate).ToListAsync();
    }
}
