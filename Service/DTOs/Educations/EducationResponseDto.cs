using System;
using System.Text.RegularExpressions;

namespace Service.DTOs.Educations;

public class EducationResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int GroupCount { get; set; }
    }
