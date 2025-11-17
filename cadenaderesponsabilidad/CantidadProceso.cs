using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cadenaderesponsabilidad
{
    internal class CantidadProceso : Proceso
    {
        private Proceso siguiente;
        public void Procesar(Solicitud solic)
        {
            // Lógica de validación: si es Barata Y la Cantidad es < 30, se detiene.
            if (solic.Tipo == TipoSolicitud.Barata && solic.Cantidad < 30)
            {
                Console.WriteLine("Error: Cantidad insuficiente para solicitud Barata.");
                return; // Detiene la ejecución y no llama al siguiente proceso.
            }

            Console.WriteLine("Cantidad Aprobada");

            // Si la validación es exitosa, pasa al siguiente proceso en la cadena.
            if (this.siguiente == null)
            {
                Console.WriteLine("Proceso OK");
            }
            else
            {
                this.siguiente.Procesar(solic);
            }
        }

        public void SigProceso(Proceso sig)
        {
            this.siguiente = sig;
        }
    }
}
