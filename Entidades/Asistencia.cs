using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Entidades;

[Index("SocioId", "FechaHoraEntrada", Name = "IX_Asistencias_Socio_Fecha")]
public partial class Asistencia
{
    [Key]
    public int AsistenciaId { get; set; }

    public int SocioId { get; set; }

    [Precision(0)]
    public DateTime FechaHoraEntrada { get; set; }

    [Precision(0)]
    public DateTime? FechaHoraSalida { get; set; }

    [StringLength(300)]
    public string? Observaciones { get; set; }

    public int? RegistradaPorUserId { get; set; }

    [ForeignKey("RegistradaPorUserId")]
    [InverseProperty("Asistencia")]
    public virtual User? RegistradaPorUser { get; set; }

    [ForeignKey("SocioId")]
    [InverseProperty("Asistencia")]
    public virtual Socio Socio { get; set; } = null!;
}
