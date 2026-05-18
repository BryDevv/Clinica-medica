using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Clinica_medica.Models
{
    public class Perro : Animal
    {

        public string Raza { get; set; } = string.Empty;
        public string Tamaño { get; set; } = string.Empty;



    }
}
