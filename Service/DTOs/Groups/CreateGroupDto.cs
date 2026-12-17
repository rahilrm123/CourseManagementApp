using System;

namespace Service.DTOs;

public class CreateGroupDto
    {
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int EducationId { get; set; }
    }
