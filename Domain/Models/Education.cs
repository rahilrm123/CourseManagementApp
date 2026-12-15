using System;
using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Models;

public class Education : BaseEntity
{
    public string Name { get; set; } = null;
    public string Color { get; set; } = null;
    public ICollection<Group> Groups { get; set; } = new List<Group>();
}
