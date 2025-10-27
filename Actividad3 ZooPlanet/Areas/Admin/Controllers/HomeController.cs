using Actividad3_ZooPlanet.Models.Entities;
using Actividad3_Zooplanet.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Actividad3_ZooPlanet.Areas.Admin.Models;
using static Actividad3_ZooPlanet.Areas.Admin.Models.AdminEspeciesViewModel;
using AdminEspecieModel = Actividad3_ZooPlanet.Areas.Admin.Models.AdminEspeciesViewModel.EspecieModel;

[Area("Admin")]
public class HomeController : Controller
{
    private readonly Repository<Especies> especieRepo;
    private readonly Repository<Clase> claseRepo;

    public HomeController(Repository<Especies> especiesRepo, Repository<Clase> claseRepo)
    {
        this.especieRepo = especiesRepo;
        this.claseRepo = claseRepo; 
    }

    public IActionResult Index()
    {
        var model = new IndexAdminEspeciesViewModel
        {
            Especies = especieRepo.GetAll()
                .Include(e => e.IdClaseNavigation)
                .Select(e => new AdminEspecieModel
                {
                    Id = e.Id,
                    Especie = e.Especie,
                    Clase = e.IdClaseNavigation.Nombre
                }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Agregar()
    {
        var vm = new AdminEspeciesViewModel.AgregarAdminEspecieViewModel
        {
            Clases = claseRepo.GetAll()
                .Select(c => new AdminEspeciesViewModel.ClaseModel
                {
                    Id = c.Id,
                    Nombre = c.Nombre
                }).ToList()
        };

        return View("AgregarEspecie", vm);
    }

    [HttpPost]
    public IActionResult Agregar(AdminEspeciesViewModel.AgregarAdminEspecieViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Clases = claseRepo.GetAll()
                .Select(c => new AdminEspeciesViewModel.ClaseModel
                {
                    Id = c.Id,
                    Nombre = c.Nombre
                }).ToList();

            return View("AgregarEspecie", vm);
        }

        string nombreArchivo = null!;
        if (vm.Imagen != null && vm.Imagen.Length > 0)
        {
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            nombreArchivo = Guid.NewGuid() + Path.GetExtension(vm.Imagen.FileName);
            var filePath = Path.Combine(uploads, nombreArchivo);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                vm.Imagen.CopyTo(fileStream);
            }
        }

        var especie = new Especies
        {
            Especie = vm.Especie,
            IdClase = vm.IdClase,
            Habitat = vm.Habitat,
            Peso = vm.Peso,
            Tamaño = vm.Tamaño,
            Observaciones = vm.Observaciones,
        };

        especieRepo.Insert(especie);
        return RedirectToAction("Index");
    }
}
