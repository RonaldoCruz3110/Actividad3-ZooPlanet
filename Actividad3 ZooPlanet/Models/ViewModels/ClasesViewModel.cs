using Actividad3_ZooPlanet.Models.Entities;

namespace Actividad3_ZooPlanet.Models.ViewModels
{
    public class ClasesViewModel
    {
        public Clase? Clase { get; set; }
        public List<Especies> Especies { get; set; } = new ();
    }
}
