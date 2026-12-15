using System;
using Domain.Common;

namespace Domain.Models;

public class StudentGroup:BaseEntity
{
    public Student Student { get; set; } = null;
    public int? StudentId { get; set; }
    public Group Group { get; set; } = null;
    public int? GroupId { get; set; }
}
