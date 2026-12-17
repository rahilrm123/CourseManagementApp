using System;

namespace Service.DTOs.Students;

public class StudentResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public List<string> GroupNames { get; set; } = new();
        public List<string> EducationNames { get; set; } = new();
    }
