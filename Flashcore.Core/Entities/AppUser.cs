using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Flashcore.Core.Entities;

public class AppUser : IdentityUser<int>
{
    // BaseEntity içindeki ortak alanlar
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

   
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}