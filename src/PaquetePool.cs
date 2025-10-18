using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace src
{
    public class PaquetePool
    {
        private Dictionary<string, Paquete> creados;
        private List<Paquete> historial;
        private object lockObj;

        public PaquetePool()
        {
            this.creados = new Dictionary<string, Paquete>();
            this.historial = new List<Paquete>();
            this.lockObj = new object();
        }

        public Paquete CrearPaquete(string destino)
        {
            lock (lockObj)
            {
                if (creados.ContainsKey(destino))
                {
                    return creados[destino];
                }

                Paquete p = new Paquete(destino);
                creados[destino] = p;
                return p;
            }
        }

        public void RegistrarEnHistorial(Paquete p)
        {
            lock (lockObj)
            {
                this.historial.Add(p);
            }
        }

        public List<Paquete> ObtenerHistorial()
        {
            lock (lockObj)
            {
                return new List<Paquete>(this.historial);
            }
        }
    }
}
