using Actividad3_ZooPlanet.Models.Entities;

namespace Actividad3_ZooPlanet.Areas.Admin.Models
{
    public class IndexViewModel
    {
        public List<EspecieModel> Especies { get; set; } = new();
    }
    public class EspecieModel
    {
        public int Id { get; set; }
        public string Especie { get; set; } = null!;
        public string Clase { get; set; } = null!;
    }
}
