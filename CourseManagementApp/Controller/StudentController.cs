using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs.Students;
using Service.Exceptions;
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
            string fullName = ConsoleHelper.ReadValidatedString("FullName: ", "Full name", 3, 120);
            int age = ConsoleHelper.ReadRangeInt("Age: ", "Age", 14, 100);
            string email = ConsoleHelper.ReadEmail("Email: ");
            string address = ConsoleHelper.ReadValidatedString("Address: ", "Address", 3, 200);

        RetrySubmit:
            try
            {
                var created = await _studentService.CreateAsync(new CreateStudentDto
                {
                    FullName = fullName,
                    Age = age,
                    Email = email,
                    Address = address
                });

                ConsoleHelper.PrintSuccess($"Yaradıldı: ID={created.Id} | FullName={created.FullName} | Age={created.Age}");
            }
            catch (DuplicateEntityException ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                email = ConsoleHelper.ReadEmail("Yeni Email: ");
                goto RetrySubmit;
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                goto RetrySubmit;
            }
        }

        private async Task GetAllAsync()
        {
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
            }
        }

        private async Task GetByIdAsync()
        {
        RetryGetById:
            int id = ConsoleHelper.ReadRangeInt("Student Id: ", "StudentId", 1, int.MaxValue);

            try
            {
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
            int id = ConsoleHelper.ReadRangeInt("Silinəcək Student Id: ", "StudentId", 1, int.MaxValue);

            try
            {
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
            int id = ConsoleHelper.ReadRangeInt("Yenilənəcək Student Id: ", "StudentId", 1, int.MaxValue);
            string? newFullName = ConsoleHelper.ReadOptionalValidatedString("Yeni FullName (boş üçün Enter): ", "Full name", 3, 120);
            int? newAge = ConsoleHelper.ReadOptionalRangeInt("Yeni Age (boş üçün Enter): ", "Age", 14, 100);
            string? newEmail = ConsoleHelper.ReadOptionalValidatedString("Yeni Email (boş üçün Enter): ", "Email", 5, 150);
            string? newAddress = ConsoleHelper.ReadOptionalValidatedString("Yeni Address (boş üçün Enter): ", "Address", 3, 200);

            try
            {
                var updated = await _studentService.UpdateAsync(id, new UpdateStudentDto
                {
                    FullName = newFullName,
                    Age = newAge,
                    Email = newEmail,
                    Address = newAddress
                });

                ConsoleHelper.PrintSuccess($"Yeniləndi: ID={updated.Id} | FullName={updated.FullName} | Age={updated.Age}");
            }
            catch (DuplicateEntityException ex)
            {
                ExceptionHelper.Handle(ex, "Student Error");
                newEmail = ConsoleHelper.ReadOptionalValidatedString("Yeni Email (boş üçün Enter): ", "Email", 5, 150);
                goto RetryUpdate;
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
            string query = ConsoleHelper.ReadValidatedString("Axtarış sözü: ", "Search query", 1, 100);

            try
            {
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
            }
        }

        private async Task AddExistStudentToGroupAsync()
        {
        RetryAddToGroup:
            int studentId = ConsoleHelper.ReadRangeInt("StudentId: ", "StudentId", 1, int.MaxValue);
            int groupId = ConsoleHelper.ReadRangeInt("GroupId: ", "GroupId", 1, int.MaxValue);

            try
            {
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