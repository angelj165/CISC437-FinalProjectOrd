using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ord.EF.Models;

[Table("AspNetUsers")]
[Index("NormalizedEmail", Name = "EmailIndex")]
[Index("NormalizedUserName", Name = "UserNameIndex", IsUnique = true)]
public partial class AspNetUsers1
{
    [Key]
    public string Id { get; set; } = null!;

    [StringLength(256)]
    public string? UserName { get; set; }

    [StringLength(256)]
    public string? NormalizedUserName { get; set; }

    [StringLength(256)]
    public string? Email { get; set; }

    [StringLength(256)]
    public string? NormalizedEmail { get; set; }

    public bool EmailConfirmed { get; set; }

    public string? PasswordHash { get; set; }

    public string? SecurityStamp { get; set; }

    public string? ConcurrencyStamp { get; set; }

    [StringLength(256)]
    public string? PhoneNumber { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    public bool TwoFactorEnabled { get; set; }

    [Precision(7)]
    public DateTimeOffset? LockoutEnd { get; set; }

    public bool LockoutEnabled { get; set; }

    [Precision(10)]
    public int AccessFailedCount { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<AspNetUserClaims1> AspNetUserClaims1 { get; set; } = new List<AspNetUserClaims1>();

    [InverseProperty("User")]
    public virtual ICollection<AspNetUserLogins1> AspNetUserLogins1 { get; set; } = new List<AspNetUserLogins1>();

    [InverseProperty("User")]
    public virtual ICollection<AspNetUserPasskeys1> AspNetUserPasskeys1 { get; set; } = new List<AspNetUserPasskeys1>();

    [InverseProperty("User")]
    public virtual ICollection<AspNetUserTokens1> AspNetUserTokens1 { get; set; } = new List<AspNetUserTokens1>();

    [ForeignKey("UserId")]
    [InverseProperty("User")]
    public virtual ICollection<AspNetRoles1> Role { get; set; } = new List<AspNetRoles1>();
}
