using Service.DTOs.Students;

namespace Service.Interfaces
{
    public interface IStudentService
    {
        Task<StudentResponseDto> CreateAsync(CreateStudentDto dto);
        Task<List<StudentResponseDto>> GetAllAsync();
        Task<StudentResponseDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task<StudentResponseDto> UpdateAsync(int id, UpdateStudentDto dto);
        Task<List<StudentResponseDto>> SearchAsync(string query);
        Task<List<StudentResponseDto>> GetAllWithGroupsAndEducationsAsync();
        Task AddExistStudentToGroupAsync(int studentId, int groupId);
    }
}