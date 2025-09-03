using System;
using System.Collections.Generic;

namespace CRUDCol.Models;

public partial class Nota
{
    public int Id { get; set; }

    public int? EstudianteId { get; set; }

    public int? MateriasId { get; set; }

    public byte? Nota1 { get; set; }

    public decimal? Valor { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Estudiante? oEstudiante { get; set; }

    public virtual Materia? oMaterias { get; set; }
}
