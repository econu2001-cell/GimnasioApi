using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("SocioId", "Activa", Name = "IX_Rutinas_Socio_Activa")]
public partial class Rutina
{
    [Key]
    public int RutinaId { get; set; }

    public int SocioId { get; set; }

    public int? EntrenadorId { get; set; }

    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Objetivo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool Activa { get; set; }

    [Precision(0)]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("EntrenadorId")]
    [InverseProperty("Rutinas")]
    public virtual Entrenadore? Entrenador { get; set; }

    [InverseProperty("Rutina")]
    public virtual ICollection<RutinaEjercicio> RutinaEjercicios { get; set; } = new List<RutinaEjercicio>();

    [ForeignKey("SocioId")]
    [InverseProperty("Rutinas")]
    public virtual Socio Socio { get; set; } = null!;
}
