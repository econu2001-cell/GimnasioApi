using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Keyless]
public partial class VSocioUltimaMembresium
{
    public int SocioId { get; set; }

    public int MembresiaId { get; set; }

    [StringLength(100)]
    public string Membresia { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }
}
