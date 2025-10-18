using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace src
{
    public class Paquete
    {
        public string Id { get; private set; }
        public string Direccion { get; private set; }
        public string Estado { get; set; }
        public DateTime FechaCreacion { get; private set; }

        public Paquete(string direccion)
        {
            this.Id = GenerarIdCorto();
            this.Direccion = direccion;
            this.Estado = "Creado";
            this.FechaCreacion = DateTime.UtcNow;
        }

        private string GenerarIdCorto()
        {
            string codigo = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            return "PKG-" + codigo;
        }
    }
}
