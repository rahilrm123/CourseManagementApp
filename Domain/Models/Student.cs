using System;
using Domain.Common;

namespace Domain.Models;

public class Student : BaseEntity
{
    public string FullName { get; set; } = null;
    public int? Age { get; set; }
    public string Email { get; set; } = null;
    public string Address { get; set; } = null;
    public ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
}
