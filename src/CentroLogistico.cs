using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace src
{
    public class CentroLogistico
    {
        private static CentroLogistico instancia = null;
        private static readonly object padlock = new object();

        private PaquetePool pool;
        private Random rnd;
        private object rndLock;

        private CentroLogistico()
        {
            this.pool = new PaquetePool();
            this.rnd = new Random();
            this.rndLock = new object();
        }

        public static CentroLogistico Instance()
        {
            if (instancia == null)
            {
                lock (padlock)
                {
                    if (instancia == null)
                    {
                        instancia = new CentroLogistico();
                    }
                }
            }
            return instancia;
        }

        public Paquete CrearYAsignarPaquete(string destino)
        {
            return this.pool.CrearPaquete(destino);
        }

        public void RegistrarEntrega(Paquete p)
        {
            this.pool.RegistrarEnHistorial(p);
        }

        public List<Paquete> ObtenerHistorial()
        {
            return this.pool.ObtenerHistorial();
        }

        public int ObtenerDelayAleatorio(int minMs, int maxMs)
        {
            lock (rndLock)
            {
                return this.rnd.Next(minMs, maxMs);
            }
        }
    }
}
