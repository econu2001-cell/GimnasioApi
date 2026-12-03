using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("UserId", Name = "UQ__Socios__1788CC4D96336658", IsUnique = true)]
public partial class Socio
{
    [Key]
    public int SocioId { get; set; }

    public int UserId { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Genero { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? AlturaCm { get; set; }

    [Column(TypeName = "decimal(6, 2)")]
    public decimal? PesoKg { get; set; }

    [StringLength(120)]
    public string? EmergenciaNombre { get; set; }

    [StringLength(25)]
    public string? EmergenciaTelefono { get; set; }

    public DateOnly FechaRegistro { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Socio")]
    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    [InverseProperty("Socio")]
    public virtual ICollection<Rutina> Rutinas { get; set; } = new List<Rutina>();

    [InverseProperty("Socio")]
    public virtual ICollection<SocioEntrenador> SocioEntrenadors { get; set; } = new List<SocioEntrenador>();

    [InverseProperty("Socio")]
    public virtual ICollection<SocioMembresium> SocioMembresia { get; set; } = new List<SocioMembresium>();

    [ForeignKey("UserId")]
    [InverseProperty("Socio")]
    public virtual User User { get; set; } = null!;
}
