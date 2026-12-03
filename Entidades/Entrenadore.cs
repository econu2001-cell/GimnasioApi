using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("UserId", Name = "UQ__Entrenad__1788CC4DF8111C35", IsUnique = true)]
public partial class Entrenadore
{
    [Key]
    public int EntrenadorId { get; set; }

    public int UserId { get; set; }

    [StringLength(120)]
    public string? Especialidad { get; set; }

    [StringLength(250)]
    public string? Certificaciones { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Entrenador")]
    public virtual ICollection<Rutina> Rutinas { get; set; } = new List<Rutina>();

    [InverseProperty("Entrenador")]
    public virtual ICollection<SocioEntrenador> SocioEntrenadors { get; set; } = new List<SocioEntrenador>();

    [ForeignKey("UserId")]
    [InverseProperty("Entrenadore")]
    public virtual User User { get; set; } = null!;
}
