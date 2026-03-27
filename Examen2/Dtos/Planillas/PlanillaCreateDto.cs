
namespace Examen2.Dtos.Planillas
{
    public class PlanillaCreateDto
    {
        public string Periodo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaPago { get; set; }
        public string Estado { get; set; }
    }
}
