using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ord.EF.Models;

[Table("AspNetUserPasskeys")]
[Index("UserId", Name = "IX_AspNetUserPasskeys_UserId")]
public partial class AspNetUserPasskeys1
{
    [Key]
    [MaxLength(1024)]
    public byte[] CredentialId { get; set; } = null!;

    public string UserId { get; set; } = null!;

    [Column(TypeName = "JSON")]
    public string Data { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("AspNetUserPasskeys1")]
    public virtual AspNetUsers1 User { get; set; } = null!;
}
