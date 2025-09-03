using System;
using System.Collections.Generic;

namespace CRUDCol.Models;

public partial class Materia
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public int? ProfesorId { get; set; }

    public virtual ICollection<Nota> Nota { get; set; } = new List<Nota>();

    public virtual Profesore? Profesor { get; set; }
}
