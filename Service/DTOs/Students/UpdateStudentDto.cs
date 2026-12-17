using System;

namespace Service.DTOs.Students;

public class UpdateStudentDto
    {
        public string? FullName { get; set; }
        public int? Age { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
