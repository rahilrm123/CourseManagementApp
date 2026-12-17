using System;
using Domain.Models;
using Repository.Data;
using Repository.Repositories.Interfaces;
using Service.Services.Interfaces;

namespace Service.Services;

public class EducationService : IEducationService
{
    private readonly IEducationRepository _educationRepository;
    public EducationService(IEducationRepository educationRepository)
    {
        _educationRepository = educationRepository;
    }
    public async Task CreateAsync(Education education)
    {
        await _educationRepository.AddAsync(education);
    }

    public void Delete(Education education)
    {
        _educationRepository.Delete(education);
    }

    public async Task<List<Education>> GetAllAsync()
    {
        return await _educationRepository.GetAllAsync();
    }

    public async Task<List<Education>> GetAllWithGroupsAsync()
    {
        return await _educationRepository.GetAllWithGroupsAsync();
    }

    public async Task<Education?> GetByIdAsync(int id)
    {
        return await _educationRepository.GetByIdAsync(id);
    }

    public async Task<List<Education>> SearchAsync(string name)
    {
        return await _educationRepository.SearchAsync(name);
    }

    public async Task<List<Education>> SortWithCreateDateAsync(bool descending = false)
    {
        return await _educationRepository.SortWithCreateDateAsync(descending);
    }

    public void Update(Education education)
    {
         _educationRepository.Update(education);
    }
}
