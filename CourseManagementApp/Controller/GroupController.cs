using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs;
using Service.DTOs.Groups;
using Service.Exceptions;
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
            string name = ConsoleHelper.ReadValidatedString("Name: ", "Name", 2, 100);
            int capacity = ConsoleHelper.ReadRangeInt("Capacity: ", "Capacity", 1, 200);
            int educationId = ConsoleHelper.ReadRangeInt("EducationId: ", "EducationId", 1, int.MaxValue);

        RetrySubmit:
            try
            {
                var created = await _groupService.CreateAsync(new CreateGroupDto
                {
                    Name = name,
                    Capacity = capacity,
                    EducationId = educationId
                });

                ConsoleHelper.PrintSuccess($"Yaradıldı: ID={created.Id} | Name={created.Name} | Capacity={created.Capacity} | Education={created.EducationName}");
            }
            catch (DuplicateEntityException ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                name = ConsoleHelper.ReadValidatedString("Yeni Name: ", "Name", 2, 100);
                goto RetrySubmit;
            }
            catch (NotFoundException ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                educationId = ConsoleHelper.ReadRangeInt("Yeni EducationId: ", "EducationId", 1, int.MaxValue);
                goto RetrySubmit;
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetrySubmit;
            }
        }

        private async Task GetAllAsync()
        {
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
            }
        }

        private async Task GetByIdAsync()
        {
        RetryGetById:
            int id = ConsoleHelper.ReadRangeInt("Group Id: ", "GroupId", 1, int.MaxValue);

            try
            {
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
            int id = ConsoleHelper.ReadRangeInt("Silinəcək Group Id: ", "GroupId", 1, int.MaxValue);

            try
            {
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
            int id = ConsoleHelper.ReadRangeInt("Yenilənəcək Group Id: ", "GroupId", 1, int.MaxValue);
            string? newName = ConsoleHelper.ReadOptionalValidatedString("Yeni Name (boş üçün Enter): ", "Name", 2, 100);
            int? newCapacity = ConsoleHelper.ReadOptionalRangeInt("Yeni Capacity (boş üçün Enter): ", "Capacity", 1, 200);
            int? newEduId = ConsoleHelper.ReadOptionalRangeInt("Yeni EducationId (boş üçün Enter): ", "EducationId", 1, int.MaxValue);

            try
            {
                var updated = await _groupService.UpdateAsync(id, new UpdateGroupDto
                {
                    Name = newName,
                    Capacity = newCapacity,
                    EducationId = newEduId
                });

                ConsoleHelper.PrintSuccess($"Yeniləndi: ID={updated.Id} | Name={updated.Name} | Capacity={updated.Capacity}");
            }
            catch (DuplicateEntityException ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                newName = ConsoleHelper.ReadOptionalValidatedString("Yeni Name (boş üçün Enter): ", "Name", 2, 100);
                goto RetryUpdate;
            }
            catch (NotFoundException ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryUpdate;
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
            string query = ConsoleHelper.ReadValidatedString("Axtarış sözü: ", "Search query", 1, 100);

            try
            {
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
        RetryFilter:
            string eduName = ConsoleHelper.ReadValidatedString("Education Name: ", "Education name", 1, 100);

            try
            {
                var results = await _groupService.FilterByEducationNameAsync(eduName);
                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Education={g.EducationName}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryFilter;
            }
        }

        private async Task GetAllWithEducationIdAsync()
        {
        RetryEduId:
            int eduId = ConsoleHelper.ReadRangeInt("EducationId: ", "EducationId", 1, int.MaxValue);

            try
            {
                var results = await _groupService.GetAllWithEducationIdAsync(eduId);
                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Capacity={g.Capacity}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
                goto RetryEduId;
            }
        }

        private async Task SortWithCapacityAsync()
        {
            bool desc = ConsoleHelper.ReadYesNo("Azalan sıra ilə olsun? (y/n): ");

            try
            {
                var results = await _groupService.SortWithCapacityAsync(desc);
                foreach (var g in results)
                {
                    Console.WriteLine($"ID={g.Id} | Name={g.Name} | Capacity={g.Capacity}");
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Group Error");
            }
        }
    }
}