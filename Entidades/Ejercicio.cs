using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("Nombre", Name = "UQ_Ejercicios_Nombre", IsUnique = true)]
public partial class Ejercicio
{
    [Key]
    public int EjercicioId { get; set; }

    [StringLength(120)]
    public string Nombre { get; set; } = null!;

    [StringLength(400)]
    public string? Descripcion { get; set; }

    [StringLength(60)]
    public string? GrupoMuscular { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Ejercicio")]
    public virtual ICollection<RutinaEjercicio> RutinaEjercicios { get; set; } = new List<RutinaEjercicio>();
}
