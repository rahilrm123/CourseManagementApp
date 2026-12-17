using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs;
using Service.DTOs.Groups;
using Service.Interfaces;

namespace CourseManagementApp.Controllers
{
    public class GroupController
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine("\n--- GROUP MENYU ---");
                Console.WriteLine($"{(int)GroupMenuOption.Create}. Create");
                Console.WriteLine($"{(int)GroupMenuOption.GetAll}. GetAll");
                Console.WriteLine($"{(int)GroupMenuOption.GetById}. GetById");
                Console.WriteLine($"{(int)GroupMenuOption.Delete}. Delete");
                Console.WriteLine($"{(int)GroupMenuOption.Update}. Update");
                Console.WriteLine($"{(int)GroupMenuOption.Search}. Search");
                Console.WriteLine($"{(int)GroupMenuOption.FilterByEducationName}. FilterByEducationName");
                Console.WriteLine($"{(int)GroupMenuOption.GetAllWithEducationId}. GetAllWithEducationId");
                Console.WriteLine($"{(int)GroupMenuOption.SortWithCapacity}. SortWithCapacity");
                Console.WriteLine($"{(int)GroupMenuOption.Back}. Back");
                Console.Write("Seçim: ");

                if (!Enum.TryParse<GroupMenuOption>(Console.ReadLine()?.Trim(), out var option) ||
                    !Enum.IsDefined(option))
                {
                    ConsoleHelper.PrintWarning("Yanlış seçim. Yenidən cəhd edin.");
                    continue;
                }

                if (option == GroupMenuOption.Back)
                {
                    break;
                }

                switch (option)
                {
                    case GroupMenuOption.Create:
                        await CreateAsync();
                        break;

                    case GroupMenuOption.GetAll:
                        await GetAllAsync();
                        break;

                    case GroupMenuOption.GetById:
                        await GetByIdAsync();
                        break;

                    case GroupMenuOption.Delete:
                        await DeleteAsync();
                        break;

                    case GroupMenuOption.Update:
                        await UpdateAsync();
                        break;

                    case GroupMenuOption.Search:
                        await SearchAsync();
                        break;

                    case GroupMenuOption.FilterByEducationName:
                        await FilterByEducationNameAsync();
                        break;

                    case GroupMenuOption.GetAllWithEducationId:
                        await GetAllWithEducationIdAsync();
                        break;

                    case GroupMenuOption.SortWithCapacity:
                        await SortWithCapacityAsync();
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
                int capacity = ConsoleHelper.ReadInt("Capacity: ");
                int educationId = ConsoleHelper.ReadInt("EducationId: ");

                var created = await _groupService.CreateAsync(new CreateGroupDto
                {
                    Name = name,
                    Capacity = capacity,
                    EducationId = educationId
                });

                ConsoleHelper.PrintSuccess($"Yaradıldı: ID={created.Id} | Name={created.Name} | Capacity={created.Capacity} | Education={created.EducationName}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryCreate;
            }
        }

        private async Task GetAllAsync()
        {
        RetryGetAll:
            try
            {
                var list = await _groupService.GetAllAsync();
                if (list.Count == 0)
                {
                    ConsoleHelper.PrintWarning("Heç bir Group tapılmadı.");
                    return;
                }

                foreach (var g in list)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Capacity={g.Capacity} | Education={g.EducationName} | Students={g.StudentCount}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryGetAll;
            }
        }

        private async Task GetByIdAsync()
        {
        RetryGetById:
            try
            {
                int id = ConsoleHelper.ReadInt("Group Id: ");
                var gOne = await _groupService.GetByIdAsync(id);
                Console.WriteLine($"ID={gOne.Id} | Name={gOne.Name} | Capacity={gOne.Capacity} | Education={gOne.EducationName}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryGetById;
            }
        }

        private async Task DeleteAsync()
        {
        RetryDelete:
            try
            {
                int id = ConsoleHelper.ReadInt("Silinəcək Group Id: ");
                await _groupService.DeleteAsync(id);
                ConsoleHelper.PrintSuccess("Group uğurla silindi.");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryDelete;
            }
        }

        private async Task UpdateAsync()
        {
        RetryUpdate:
            try
            {
                int id = ConsoleHelper.ReadInt("Yenilənəcək Group Id: ");
                string? newName = ConsoleHelper.ReadOptionalString("Yeni Name (boş üçün Enter): ");
                int? newCapacity = ConsoleHelper.ReadOptionalInt("Yeni Capacity (boş üçün Enter): ");
                int? newEduId = ConsoleHelper.ReadOptionalInt("Yeni EducationId (boş üçün Enter): ");

                var updated = await _groupService.UpdateAsync(id, new UpdateGroupDto
                {
                    Name = newName,
                    Capacity = newCapacity,
                    EducationId = newEduId
                });

                ConsoleHelper.PrintSuccess($"Yeniləndi: ID={updated.Id} | Name={updated.Name} | Capacity={updated.Capacity}");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryUpdate;
            }
        }

        private async Task SearchAsync()
        {
        RetrySearch:
            try
            {
                string query = ConsoleHelper.ReadRequiredString("Axtarış sözü: ");
                var results = await _groupService.SearchAsync(query);

                if (results.Count == 0)
                {
                    ConsoleHelper.PrintWarning("Uyğun qrup tapılmadı.");
                    return;
                }

                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Capacity={g.Capacity}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetrySearch;
            }
        }

        private async Task FilterByEducationNameAsync()
        {
        RetryFilterByEducationName:
            try
            {
                string eduName = ConsoleHelper.ReadRequiredString("Education Name: ");
                var results = await _groupService.FilterByEducationNameAsync(eduName);

                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Education={g.EducationName}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryFilterByEducationName;
            }
        }

        private async Task GetAllWithEducationIdAsync()
        {
        RetryGetAllWithEducationId:
            try
            {
                int eduId = ConsoleHelper.ReadInt("EducationId: ");
                var results = await _groupService.GetAllWithEducationIdAsync(eduId);

                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Capacity={g.Capacity}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryGetAllWithEducationId;
            }
        }

        private async Task SortWithCapacityAsync()
        {
        RetrySortWithCapacity:
            try
            {
                bool desc = ConsoleHelper.ReadYesNo("Azalan sıra ilə olsun? (y/n): ");
                var results = await _groupService.SortWithCapacityAsync(desc);

                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Capacity={g.Capacity}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetrySortWithCapacity;
            }
        }
    }
}