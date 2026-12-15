using System;

namespace Domain.Models;

public class StudentGroup
{
    public Student Student { get; set; }
    public int StudentId { get; set; }
    public Group Group { get; set; }
    public int GroupId { get; set; }
}
