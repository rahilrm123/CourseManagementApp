using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs.Educations;
using Service.Exceptions;
using Service.Interfaces;

namespace CourseManagementApp.Controllers
{
    public class EducationController
    {
        private readonly IEducationService _educationService;

        public EducationController(IEducationService educationService)
        {
            _educationService = educationService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine("\n--- EDUCATION MENYU ---");
                Console.WriteLine($"{(int)EducationMenuOption.Create}. Create");
                Console.WriteLine($"{(int)EducationMenuOption.GetAll}. GetAll");
                Console.WriteLine($"{(int)EducationMenuOption.GetById}. GetById");
                Console.WriteLine($"{(int)EducationMenuOption.Delete}. Delete");
                Console.WriteLine($"{(int)EducationMenuOption.Update}. Update");
                Console.WriteLine($"{(int)EducationMenuOption.Search}. Search");
                Console.WriteLine($"{(int)EducationMenuOption.GetAllWithGroups}. GetAllWithGroups");
                Console.WriteLine($"{(int)EducationMenuOption.SortWithCreatedDate}. SortWithCreatedDate");
                Console.WriteLine($"{(int)EducationMenuOption.Back}. Back");
                Console.Write("Seçim: ");

                if (!Enum.TryParse<EducationMenuOption>(Console.ReadLine()?.Trim(), out var option) ||
                    !Enum.IsDefined(option))
                {
                    ConsoleHelper.PrintWarning("Yanlış seçim. Yenidən cəhd edin.");
                    continue;
                }

                if (option == EducationMenuOption.Back)
                {
                    break;
                }

                switch (option)
                {
                    case EducationMenuOption.Create:
                        await CreateAsync();
                        break;

                    case EducationMenuOption.GetAll:
                        await GetAllAsync();
                        break;

                    case EducationMenuOption.GetById:
                        await GetByIdAsync();
                        break;

                    case EducationMenuOption.Delete:
                        await DeleteAsync();
                        break;

                    case EducationMenuOption.Update:
                        await UpdateAsync();
                        break;

                    case EducationMenuOption.Search:
                        await SearchAsync();
                        break;

                    case EducationMenuOption.GetAllWithGroups:
                        await GetAllWithGroupsAsync();
                        break;

                    case EducationMenuOption.SortWithCreatedDate:
                        await SortWithCreatedDateAsync();
                        break;
                }
            }
        }

        private async Task CreateAsync()
        {
            string name = ConsoleHelper.ReadValidatedString("Name: ", "Name", 2, 100);
            string color = ConsoleHelper.ReadValidatedString("Color: ", "Color", 2, 30);

        RetrySubmit:
            try
            {
                var created = await _educationService.CreateAsync(new CreateEducationDto
                {
                    Name = name,
                    Color = color
                });

                ConsoleHelper.PrintSuccess($"Yaradıldı: ID={created.Id} | Name={created.Name} | Color={created.Color}");
            }
            catch (DuplicateEntityException ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                name = ConsoleHelper.ReadValidatedString("Yeni Name: ", "Name", 2, 100);
                goto RetrySubmit;
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                goto RetrySubmit;
            }
        }

        private async Task GetAllAsync()
        {
            try
            {
                var list = await _educationService.GetAllAsync();
                if (list.Count == 0)
                {
                    ConsoleHelper.PrintWarning("Heç bir Education tapılmadı.");
                    return;
                }

                foreach (var e in list)
                {
                    Console.WriteLine($"ID={e.Id} | Name={e.Name} | Color={e.Color} | Created={e.CreatedDate:yyyy-MM-dd}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
            }
        }

        private async Task GetByIdAsync()
        {
        RetryGetById:
            int id = ConsoleHelper.ReadRangeInt("Education Id: ", "EducationId", 1, int.MaxValue);

            try
            {
                var one = await _educationService.GetByIdAsync(id);
                Console.WriteLine($"ID={one.Id} | Name={one.Name} | Color={one.Color}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                goto RetryGetById;
            }
        }

        private async Task DeleteAsync()
        {
        RetryDelete:
            int id = ConsoleHelper.ReadRangeInt("Silinəcək Education Id: ", "EducationId", 1, int.MaxValue);

            try
            {
                await _educationService.DeleteAsync(id);
                ConsoleHelper.PrintSuccess("Education uğurla silindi.");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                goto RetryDelete;
            }
        }

        private async Task UpdateAsync()
        {
        RetryUpdate:
            int id = ConsoleHelper.ReadRangeInt("Yenilənəcək Education Id: ", "EducationId", 1, int.MaxValue);
            string? newName = ConsoleHelper.ReadOptionalValidatedString("Yeni Name (boş üçün Enter): ", "Name", 2, 100);
            string? newColor = ConsoleHelper.ReadOptionalValidatedString("Yeni Color (boş üçün Enter): ", "Color", 2, 30);

            try
            {
                var updated = await _educationService.UpdateAsync(id, new UpdateEducationDto
                {
                    Name = newName,
                    Color = newColor
                });

                ConsoleHelper.PrintSuccess($"Yeniləndi: ID={updated.Id} | Name={updated.Name} | Color={updated.Color}");
            }
            catch (DuplicateEntityException ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                newName = ConsoleHelper.ReadOptionalValidatedString("Yeni Name (boş üçün Enter): ", "Name", 2, 100);
                goto RetryUpdate;
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                goto RetryUpdate;
            }
        }

        private async Task SearchAsync()
        {
        RetrySearch:
            string query = ConsoleHelper.ReadValidatedString("Axtarış sözü: ", "Search query", 1, 100);

            try
            {
                var results = await _educationService.SearchAsync(query);
                if (results.Count == 0)
                {
                    ConsoleHelper.PrintWarning("Uyğun nəticə tapılmadı.");
                    return;
                }

                foreach (var e in results)
                {
                    Console.WriteLine($"ID={e.Id} | Name={e.Name} | Color={e.Color}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                goto RetrySearch;
            }
        }

        private async Task GetAllWithGroupsAsync()
        {
            try
            {
                var list = await _educationService.GetAllWithGroupsAsync();
                foreach (var e in list)
                {
                    Console.WriteLine($"ID={e.Id} | Name={e.Name} | GroupCount={e.GroupCount}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
            }
        }

        private async Task SortWithCreatedDateAsync()
        {
            bool desc = ConsoleHelper.ReadYesNo("Azalan sıra ilə olsun? (y/n): ");

            try
            {
                var list = await _educationService.SortWithCreatedDateAsync(desc);
                foreach (var e in list)
                {
                    Console.WriteLine($"ID={e.Id} | Name={e.Name} | Created={e.CreatedDate:yyyy-MM-dd HH:mm}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
            }
        }
    }
}