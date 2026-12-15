using System;
using Domain.Common;

namespace Domain.Models;

public class User : BaseEntity
{
    public string FullName { get; set; } = null;
    public string UserName { get; set; } = null; 
    public string Email { get; set; } = null;
    public string Password { get; set; } = null;
}
