using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[PrimaryKey("SocioId", "EntrenadorId")]
[Table("SocioEntrenador")]
public partial class SocioEntrenador
{
    [Key]
    public int SocioId { get; set; }

    [Key]
    public int EntrenadorId { get; set; }

    public DateOnly FechaAsignacion { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("EntrenadorId")]
    [InverseProperty("SocioEntrenadors")]
    public virtual Entrenadore Entrenador { get; set; } = null!;

    [ForeignKey("SocioId")]
    [InverseProperty("SocioEntrenadors")]
    public virtual Socio Socio { get; set; } = null!;
}
