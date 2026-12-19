using System;
using Domain.Common;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository.Data;
public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Education> Educations { get; set; } = null!;
    public DbSet<Group> Groups { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<StudentGroup> StudentGroups { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
             optionsBuilder.UseSqlServer(
    "Server=localhost,1433;Database=CourseManagementAppDb;User Id=sa;Password=Test123!;TrustServerCertificate=True;"
             );
        }
    }

protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------------------------------------------------------
        // PRIMARY KEYS (BaseEntity-dən gələn Id bütün modellərdə PK-dır)
        // ---------------------------------------------------------
        modelBuilder.Entity<Education>().HasKey(e => e.Id);
        modelBuilder.Entity<Group>().HasKey(g => g.Id);
        modelBuilder.Entity<Student>().HasKey(s => s.Id);
        modelBuilder.Entity<StudentGroup>().HasKey(sg => sg.Id);
        modelBuilder.Entity<User>().HasKey(u => u.Id);

        // ---------------------------------------------------------
        // 1. ONE-TO-MANY: Education (1) -> Groups (Many)
        // Hər Group bir Education-a aiddir, bir Education-un çoxlu Group-u var
        // ---------------------------------------------------------
        modelBuilder.Entity<Education>()
            .HasMany(e => e.Groups)
            .WithOne(g => g.Education)
            .HasForeignKey(g => g.EducationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Group>()
            .HasOne(g => g.Education)
            .WithMany(e => e.Groups)
            .HasForeignKey(g => g.EducationId)
            .OnDelete(DeleteBehavior.Restrict);

        // ---------------------------------------------------------
        // 2. MANY-TO-MANY: Group <-> Student (aralıq model: StudentGroup)
        // Bir Student bir neçə Group-da, bir Group-da isə çoxlu Student ola bilər
        // ---------------------------------------------------------
        modelBuilder.Entity<Student>()
            .HasMany(s => s.StudentGroups)
            .WithOne(sg => sg.Student)
            .HasForeignKey(sg => sg.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Group>()
            .HasMany(g => g.StudentGroups)
            .WithOne(sg => sg.Group)
            .HasForeignKey(sg => sg.GroupId)
            .OnDelete(DeleteBehavior.Cascade);

        // Eyni tələbənin eyni qrupa təkrar əlavə olunmasının qarşısı
        modelBuilder.Entity<StudentGroup>()
            .HasIndex(sg => new { sg.StudentId, sg.GroupId })
            .IsUnique();

        // ---------------------------------------------------------
        // 3. USER: Username və Email unikal olmalıdır
        // ---------------------------------------------------------
        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserName)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .ValueGeneratedOnAdd();
        // ---------------------------------------------------------
        // 4. MƏCBURİ SAHƏLƏR (NOT NULL)
        // ---------------------------------------------------------
        modelBuilder.Entity<Education>().Property(e => e.Name).IsRequired();
        modelBuilder.Entity<Education>().Property(e => e.Color).IsRequired();

        modelBuilder.Entity<Group>().Property(g => g.Name).IsRequired();
        modelBuilder.Entity<Group>().Property(g => g.Capacity).IsRequired();

        modelBuilder.Entity<Student>().Property(s => s.FullName).IsRequired();
        modelBuilder.Entity<Student>().Property(s => s.Age).IsRequired();
        modelBuilder.Entity<Student>().Property(s => s.Email).IsRequired();
        modelBuilder.Entity<Student>().Property(s => s.Address).IsRequired();

        modelBuilder.Entity<User>().Property(u => u.FullName).IsRequired();
        modelBuilder.Entity<User>().Property(u => u.UserName).IsRequired();
        modelBuilder.Entity<User>().Property(u => u.Email).IsRequired();
        modelBuilder.Entity<User>().Property(u => u.Password).IsRequired();
    }
}