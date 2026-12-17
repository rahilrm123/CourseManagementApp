using System;

namespace Service.DTOs.Groups;

public class GroupResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public DateTime CreatedDate { get; set; }
        public int EducationId { get; set; }
        public string EducationName { get; set; } = string.Empty;
        public int StudentCount { get; set; }
    }
