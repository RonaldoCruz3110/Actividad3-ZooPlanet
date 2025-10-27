namespace Actividad3_ZooPlanet.Areas.Admin.Models
{
    public class AdminEspeciesViewModel
    {
        // 🔹 Vista principal: listado de especies + clases
        public class IndexAdminEspeciesViewModel
        {
            public IEnumerable<ClaseModel> Clases { get; set; } = null!;
            public IEnumerable<EspecieModel> Especies { get; set; } = null!;
            public int IdClaseSeleccionada { get; set; }
        }

        // 🔹 Modelo base para Especie
        public class EspecieModel
        {
            public int Id { get; set; }
            public string Especie { get; set; } = null!;
            public string Clase { get; set; } = null!;
        }

        // 🔹 Modelo base para Clase
        public class ClaseModel
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = null!;
        }

        // 🔹 Agregar especie
        public class AgregarAdminEspecieViewModel
        {
            public string Especie { get; set; } = null!;
            public int IdClase { get; set; }
            public string Habitat { get; set; } = null!;
            public double Peso { get; set; }
            public int Tamaño { get; set; }
            public string Observaciones { get; set; } = null!;
            public IEnumerable<ClaseModel> Clases { get; set; } = null!;
            public IFormFile Imagen { get; set; } = null!;
        }

        // 🔹 Editar especie (hereda de Agregar)
        public class EditarAdminEspecieViewModel : AgregarAdminEspecieViewModel
        {
            public int Id { get; set; }
        }

        // 🔹 Eliminar especie (solo muestra datos)
        public class EliminarAdminEspecieViewModel : EspecieModel
        {
        }
    }
}
