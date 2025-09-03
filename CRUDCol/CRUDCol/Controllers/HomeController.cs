using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using CRUDCol.Models;
using CRUDCol.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CRUDCol.Controllers
{
    public class HomeController : Controller
    {
        private readonly ColegioContext _DBContext;

        public HomeController(ColegioContext context)
        {
            _DBContext = context;
        }

        public IActionResult Index()
        {
            List<Estudiante> Lista = _DBContext.Estudiantes.Include(c => c.Nota).ToList();
            return View(Lista);
        }

        [HttpGet]
        public IActionResult Estudiante_Detalle()
        {
            EstudianteVM oEstudianteVM = new EstudianteVM()
            {
                oEstudiante = new Estudiante(),
                oListaNota = _DBContext.Notas.Select(Nota => new SelectListItem()
                {
                    Text = Nota.ToString(),

                }).ToList()
            };
            return View(oEstudianteVM);
        }
            


            [HttpPost]
             public IActionResult Estudiante_Detalle(EstudianteVM oEstudianteVM)
            {
                if (oEstudianteVM.oEstudiante.Id ==0) {
                _DBContext.Estudiantes.Add(oEstudianteVM.oEstudiante);
                    
                
                }
            _DBContext.SaveChanges();

             return RedirectToAction("Index", "Home");
            }

        }


    }



