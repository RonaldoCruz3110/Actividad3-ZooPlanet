using Actividad3_Zooplanet.Models.Viewmodels;
using Actividad3_Zooplanet.Services;
using Microsoft.AspNetCore.Mvc;

namespace Actividad3_Zooplanet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClasesService clasesService;
        public HomeController(ClasesService clasesService)
        {
            this.clasesService = clasesService ?? throw new ArgumentNullException(nameof(clasesService));
        }


        public IActionResult Index()
        {
            var vm = new IndexViewModel
            {
                Clase = clasesService.ObtenerClases()
            };
            return View(vm);
        }

        public IActionResult Clases(string nombre)
        {
            var vm = clasesService.ObtenerEspeciesPorClase(nombre);
            return View(vm);
        }
        public IActionResult Detalles(int id)
        {
            var vm = clasesService.ObtenerDetalleEspecie(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

    }
}
