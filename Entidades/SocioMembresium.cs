using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("Estado", "FechaFin", Name = "IX_SocioMembresia_Estado_FechaFin")]
[Index("SocioId", Name = "IX_SocioMembresia_Socio")]
public partial class SocioMembresium
{
    [Key]
    public int SocioMembresiaId { get; set; }

    public int SocioId { get; set; }

    public int MembresiaId { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal MontoPagado { get; set; }

    [StringLength(300)]
    public string? Notas { get; set; }

    [Precision(0)]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("MembresiaId")]
    [InverseProperty("SocioMembresia")]
    public virtual Membresia Membresia { get; set; } = null!;

    [ForeignKey("SocioId")]
    [InverseProperty("SocioMembresia")]
    public virtual Socio Socio { get; set; } = null!;
}
