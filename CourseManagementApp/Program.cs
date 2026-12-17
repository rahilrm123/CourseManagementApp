using System.Text;
using CourseManagementApp.Controllers;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.Interfaces;
using Service.Interfaces;
using Service.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Öz SQL Server connection string-ini bura yaz
string connectionString = "Server=localhost,1433;Database=KursIdareetmeDb;User Id=sa;Password=Your_Strong_Password123;TrustServerCertificate=True;";

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

await using var context = new AppDbContext(optionsBuilder.Options);

// Repositories
IUserRepository userRepository = new UserRepository(context);
IEducationRepository educationRepository = new EducationRepository(context);
IGroupRepository groupRepository = new GroupRepository(context);
IStudentRepository studentRepository = new StudentRepository(context);

// Services
IAuthService authService = new AuthService(userRepository);
IEducationService educationService = new EducationService(educationRepository);
IGroupService groupService = new GroupService(groupRepository, educationRepository);
IStudentService studentService = new StudentService(studentRepository, groupRepository);

// Controllers
var authController = new AuthController(authService);
var educationController = new EducationController(educationService);
var groupController = new GroupController(groupService);
var studentController = new StudentController(studentService);
var menuController = new MenuController(authController, educationController, groupController, studentController);

await menuController.StartAsync();