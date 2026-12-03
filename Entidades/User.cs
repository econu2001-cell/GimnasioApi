using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("Email", Name = "UQ_Users_Email", IsUnique = true)]
[Index("NormalizedEmail", Name = "UQ_Users_NormalizedEmail", IsUnique = true)]
[Index("NormalizedUserName", Name = "UQ_Users_NormalizedUserName", IsUnique = true)]
[Index("UserName", Name = "UQ_Users_UserName", IsUnique = true)]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    [StringLength(100)]
    public string UserName { get; set; } = null!;

    [StringLength(100)]
    public string NormalizedUserName { get; set; } = null!;

    [StringLength(256)]
    public string Email { get; set; } = null!;

    [StringLength(256)]
    public string NormalizedEmail { get; set; } = null!;

    [StringLength(512)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(25)]
    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    [Precision(0)]
    public DateTime? LastLoginAt { get; set; }

    [Precision(0)]
    public DateTime CreatedAt { get; set; }

    [Precision(0)]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("RegistradaPorUser")]
    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    [InverseProperty("User")]
    public virtual Entrenadore? Entrenadore { get; set; }

    [InverseProperty("User")]
    public virtual Socio? Socio { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
