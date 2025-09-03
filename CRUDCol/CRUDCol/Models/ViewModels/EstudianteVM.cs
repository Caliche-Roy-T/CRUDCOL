using Microsoft.AspNetCore.Mvc.Rendering;

namespace CRUDCol.Models.ViewModels
{
    public class EstudianteVM
    {
        public Estudiante oEstudiante { get; set; }

        public List<SelectListItem> oListaNota { get; set; }
    }
}
