using System;

namespace Service.DTOs.Groups;

public class UpdateGroupDto
    {
        public string? Name { get; set; }
        public int? Capacity { get; set; }
        public int? EducationId { get; set; }
    }
