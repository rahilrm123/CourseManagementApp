using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs.Students;
using Service.Interfaces;

namespace CourseManagementApp.Controllers
{
    public class StudentController
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine("\n--- STUDENT MENYU ---");
                Console.WriteLine($"{(int)StudentMenuOption.Create}. Create");
                Console.WriteLine($"{(int)StudentMenuOption.GetAll}. GetAll");
                Console.WriteLine($"{(int)StudentMenuOption.GetById}. GetById");
                Console.WriteLine($"{(int)StudentMenuOption.Delete}. Delete");
                Console.WriteLine($"{(int)StudentMenuOption.Update}. Update");
                Console.WriteLine($"{(int)StudentMenuOption.Search}. Search");
                Console.WriteLine($"{(int)StudentMenuOption.GetAllWithGroupsAndEducations}. GetAllWithGroupsAndEducations");
                Console.WriteLine($"{(int)StudentMenuOption.AddExistStudentToGroup}. AddExistStudentToGroup");
                Console.WriteLine($"{(int)StudentMenuOption.Back}. Back");
                Console.Write("Seçim: ");

                if (!Enum.TryParse<StudentMenuOption>(Console.ReadLine()?.Trim(), out var option) ||
                    !Enum.IsDefined(option))
                {
                    ConsoleHelper.PrintWarning("Yanlış seçim. Yenidən cəhd edin.");
                    continue;
                }

                if (option == StudentMenuOption.Back)
                {
                    break;
                }

                switch (option)
                {
                    case StudentMenuOption.Create:
                        await CreateAsync();
                        break;

                    case StudentMenuOption.GetAll:
                        await GetAllAsync();
                        break;

                    case StudentMenuOption.GetById:
                        await GetByIdAsync();
                        break;

                    case StudentMenuOption.Delete:
                        await DeleteAsync();
                        break;

                    case StudentMenuOption.Update:
                        await UpdateAsync();
                        break;

                    case StudentMenuOption.Search:
                        await SearchAsync();
                        break;

                    case StudentMenuOption.GetAllWithGroupsAndEducations:
                        await GetAllWithGroupsAndEducationsAsync();
                        break;

                    case StudentMenuOption.AddExistStudentToGroup:
                        await AddExistStudentToGroupAsync();
                        break;
                }
            }
        }

        private async Task CreateAsync()
        {
        RetryCreate:
            try
            {
                string fullName = ConsoleHelper.ReadRequiredString("FullName: ");
                int age = ConsoleHelper.ReadInt("Age: ");
                string email = ConsoleHelper.ReadRequiredString("Email: ");
                string address = ConsoleHelper.ReadRequiredString("Address: ");

                var created = await _studentService.CreateAsync(new CreateStudentDto
                {
                    FullName = fullName,
                    Age = age,
                    Email = email,
                    Address = address
                });

                ConsoleHelper.PrintSuccess($"Yaradıldı: ID={created.Id} | FullName={created.FullName} | Age={created.Age}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryCreate;
            }
        }

        private async Task GetAllAsync()
        {
        RetryGetAll:
            try
            {
                var list = await _studentService.GetAllAsync();
                if (list.Count == 0)
                {
                    ConsoleHelper.PrintWarning("Heç bir Student tapılmadı.");
                    return;
                }

                foreach (var s in list)
                {
                    Console.WriteLine($"ID={s.Id} | FullName={s.FullName} | Age={s.Age} | Email={s.Email} | Address={s.Address}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryGetAll;
            }
        }

        private async Task GetByIdAsync()
        {
        RetryGetById:
            try
            {
                int id = ConsoleHelper.ReadInt("Student Id: ");
                var sOne = await _studentService.GetByIdAsync(id);
                Console.WriteLine($"ID={sOne.Id} | FullName={sOne.FullName} | Age={sOne.Age} | Email={sOne.Email}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryGetById;
            }
        }

        private async Task DeleteAsync()
        {
        RetryDelete:
            try
            {
                int id = ConsoleHelper.ReadInt("Silinəcək Student Id: ");
                await _studentService.DeleteAsync(id);
                ConsoleHelper.PrintSuccess("Student uğurla silindi.");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryDelete;
            }
        }

        private async Task UpdateAsync()
        {
        RetryUpdate:
            try
            {
                int id = ConsoleHelper.ReadInt("Yenilənəcək Student Id: ");
                string? newFullName = ConsoleHelper.ReadOptionalString("Yeni FullName (boş üçün Enter): ");
                int? newAge = ConsoleHelper.ReadOptionalInt("Yeni Age (boş üçün Enter): ");
                string? newEmail = ConsoleHelper.ReadOptionalString("Yeni Email (boş üçün Enter): ");
                string? newAddress = ConsoleHelper.ReadOptionalString("Yeni Address (boş üçün Enter): ");

                var updated = await _studentService.UpdateAsync(id, new UpdateStudentDto
                {
                    FullName = newFullName,
                    Age = newAge,
                    Email = newEmail,
                    Address = newAddress
                });

                ConsoleHelper.PrintSuccess($"Yeniləndi: ID={updated.Id} | FullName={updated.FullName} | Age={updated.Age}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryUpdate;
            }
        }

        private async Task SearchAsync()
        {
        RetrySearch:
            try
            {
                string query = ConsoleHelper.ReadRequiredString("Axtarış sözü: ");
                var results = await _studentService.SearchAsync(query);

                if (results.Count == 0)
                {
                    ConsoleHelper.PrintWarning("Uyğun tələbə tapılmadı.");
                    return;
                }

                foreach (var s in results)
                {
                    Console.WriteLine($"ID={s.Id} | FullName={s.FullName} | Email={s.Email}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetrySearch;
            }
        }

        private async Task GetAllWithGroupsAndEducationsAsync()
        {
        RetryGetAllWithGroupsAndEducations:
            try
            {
                var list = await _studentService.GetAllWithGroupsAndEducationsAsync();
                foreach (var s in list)
                {
                    string groupsText = s.GroupNames.Count > 0 ? string.Join(", ", s.GroupNames) : "Yoxdur";
                    string edusText = s.EducationNames.Count > 0 ? string.Join(", ", s.EducationNames) : "Yoxdur";
                    Console.WriteLine($"ID={s.Id} | FullName={s.FullName} | Groups=[{groupsText}] | Educations=[{edusText}]");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryGetAllWithGroupsAndEducations;
            }
        }

        private async Task AddExistStudentToGroupAsync()
        {
        RetryAddToGroup:
            try
            {
                int studentId = ConsoleHelper.ReadInt("StudentId: ");
                int groupId = ConsoleHelper.ReadInt("GroupId: ");

                await _studentService.AddExistStudentToGroupAsync(studentId, groupId);
                ConsoleHelper.PrintSuccess("Tələbə qrupa uğurla əlavə edildi.");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetryAddToGroup;
            }
        }
    }
}