using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("Nombre", Name = "UQ_Membresias_Nombre", IsUnique = true)]
public partial class Membresia
{
    [Key]
    public int MembresiaId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public int DuracionDias { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Precio { get; set; }

    public bool EsRenovable { get; set; }

    public bool IsActive { get; set; }

    [Precision(0)]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Membresia")]
    public virtual ICollection<SocioMembresium> SocioMembresia { get; set; } = new List<SocioMembresium>();
}
