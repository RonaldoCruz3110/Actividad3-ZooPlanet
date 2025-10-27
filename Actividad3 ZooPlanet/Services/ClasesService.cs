using Actividad3_Zooplanet.Models.Viewmodels;
using Actividad3_Zooplanet.Repositories;
using Actividad3_ZooPlanet.Models.Entities;
using Actividad3_ZooPlanet.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Actividad3_Zooplanet.Services
{
    public class ClasesService
    {
        private readonly Repository<Clase> repositoryClases;
        private readonly Repository<Especies> repositoryEspecies;


        public ClasesService(Repository<Clase> repoClase, Repository<Especies> repoEspecie)
        {
            repositoryClases = repoClase;
            repositoryEspecies = repoEspecie;
        }

        public List<Clase> ObtenerClases()
        {
            return repositoryClases.GetAll().ToList();
        }

        public Clase? ObtenerClasePorNombre(string nombre)
        {
            return repositoryClases.GetAll().FirstOrDefault(c => c.Nombre == nombre);
        }

        public ClasesViewModel ObtenerEspeciesPorClase(string nombreClase)
        {
            var clase = repositoryClases.GetAll().FirstOrDefault(c => c.Nombre == nombreClase);

            if (clase == null) return new ClasesViewModel();

            var especies = repositoryEspecies.GetAll()
                .Where(e => e.IdClase == clase.Id)
                .ToList();

            return new ClasesViewModel
            {
                Clase = clase,
                Especies = especies
            };
        }
        public DetallesEspeciesViewModel ObtenerDetalleEspecie(int id)
        {
            var especie = repositoryEspecies.GetAll()
                .Include(e => e.IdClaseNavigation)
                .FirstOrDefault(e => e.Id == id);

            if (especie == null) return null!;

            return new DetallesEspeciesViewModel
            {
                Id = especie.Id,
                Especie = especie.Especie,
                Clase = especie.IdClaseNavigation?.Nombre ?? "Desconocido",
                Habitat = especie.Habitat,
                Peso = especie.Peso,
                Tamaño = especie.Tamaño,
                Observaciones = especie.Observaciones,
            };
        }
    }
}
