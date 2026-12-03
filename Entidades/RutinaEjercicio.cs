using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[PrimaryKey("RutinaId", "EjercicioId")]
[Index("RutinaId", "Orden", Name = "IX_RutinaEjercicios_Rutina_Orden")]
public partial class RutinaEjercicio
{
    [Key]
    public int RutinaId { get; set; }

    [Key]
    public int EjercicioId { get; set; }

    public int Orden { get; set; }

    public int? Series { get; set; }

    public int? Repeticiones { get; set; }

    [Column(TypeName = "decimal(6, 2)")]
    public decimal? PesoObjetivoKg { get; set; }

    public int? DuracionSegundos { get; set; }

    public int? DescansoSegundos { get; set; }

    [StringLength(250)]
    public string? Notas { get; set; }

    [ForeignKey("EjercicioId")]
    [InverseProperty("RutinaEjercicios")]
    public virtual Ejercicio Ejercicio { get; set; } = null!;

    [ForeignKey("RutinaId")]
    [InverseProperty("RutinaEjercicios")]
    public virtual Rutina Rutina { get; set; } = null!;
}
