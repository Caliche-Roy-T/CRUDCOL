using System;
using System.Collections.Generic;

namespace CRUDCol.Models;

public partial class Estudiante
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Correo { get; set; }

    public virtual ICollection<Nota> Nota { get; set; } = new List<Nota>();

    
}
