using System;

namespace Service.DTOs.Students;

public class CreateStudentDto
    {
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
