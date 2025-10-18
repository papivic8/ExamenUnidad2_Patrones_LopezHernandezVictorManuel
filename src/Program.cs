using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace src
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Simulación - Centro Logístico\n");

            CentroLogistico centro = CentroLogistico.Instance();

            // Direcciones 
            string[] direcciones = new string[] {
            "Av. de las Colinas 13",
            "Calle Gladiola 15",
            "Blvd. Agua Caliente 101"};


            for (int i = 0; i < 3; i++)
            {
                string direccion = direcciones[i % direcciones.Length];
                Paquete paquete = centro.CrearYAsignarPaquete(direccion);

                Console.WriteLine("[Creado]  " + paquete.Id + " -> " + paquete.Direccion + " | " + paquete.FechaCreacion.ToString("HH:mm:ss"));

                int espera = centro.ObtenerDelayAleatorio(300, 900);
                Thread.Sleep(espera);

                paquete.Estado = "Entregado";
                centro.RegistrarEntrega(paquete);

                Console.WriteLine("[Entregado] " + paquete.Id + " en " + paquete.Direccion);
            }

            Console.WriteLine("\nHistorial de entregas:");
            List<Paquete> historial = centro.ObtenerHistorial();
            foreach (Paquete p in historial)
            {
                Console.WriteLine(p.Id + " | " + p.Direccion + " | " + p.Estado + " | " + p.FechaCreacion.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            Console.WriteLine();
        }
    }
}
