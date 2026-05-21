using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ord.EF.Models;

[Keyless]
[Table("ZIPCODE_LOAD")]
public partial class ZipcodeLoad
{
    [Column("ZIPCODE")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Zipcode { get; set; }

    [Column("ZIPCODE_TYPE")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ZipcodeType { get; set; }

    [Column("CITY")]
    [StringLength(100)]
    [Unicode(false)]
    public string? City { get; set; }

    [Column("STATE")]
    [StringLength(10)]
    [Unicode(false)]
    public string? State { get; set; }
}
