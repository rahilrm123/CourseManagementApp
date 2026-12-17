using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs.Educations;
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
        RetryCreate:
            try
            {
                string name = ConsoleHelper.ReadRequiredString("Name: ");
                string color = ConsoleHelper.ReadRequiredString("Color: ");

                var created = await _educationService.CreateAsync(new CreateEducationDto
                {
                    Name = name,
                    Color = color
                });

                ConsoleHelper.PrintSuccess($"Yaradıldı: ID={created.Id} | Name={created.Name} | Color={created.Color}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Education Error");
                goto RetryCreate;
            }
        }

        private async Task GetAllAsync()
        {
        RetryGetAll:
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
                goto RetryGetAll;
            }
        }

        private async Task GetByIdAsync()
        {
        RetryGetById:
            try
            {
                int id = ConsoleHelper.ReadInt("Education Id: ");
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
            try
            {
                int id = ConsoleHelper.ReadInt("Silinəcək Education Id: ");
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
            try
            {
                int id = ConsoleHelper.ReadInt("Yenilənəcək Education Id: ");
                string? newName = ConsoleHelper.ReadOptionalString("Yeni Name (boş üçün Enter): ");
                string? newColor = ConsoleHelper.ReadOptionalString("Yeni Color (boş üçün Enter): ");

                var updated = await _educationService.UpdateAsync(id, new UpdateEducationDto
                {
                    Name = newName,
                    Color = newColor
                });

                ConsoleHelper.PrintSuccess($"Yeniləndi: ID={updated.Id} | Name={updated.Name} | Color={updated.Color}");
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
            try
            {
                string query = ConsoleHelper.ReadRequiredString("Axtarış sözü: ");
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
            try
            {
                bool desc = ConsoleHelper.ReadYesNo("Azalan sıra ilə olsun? (y/n): ");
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