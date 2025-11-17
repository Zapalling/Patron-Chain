// See https://aka.ms/new-console-template for more information

using cadenaderesponsabilidad;

Proceso p = new PesadoProceso();
Proceso p2 = new CalidadProceso();
Proceso p3 = new CantidadProceso();

p.SigProceso(p3);
p.SigProceso(p2);

Solicitud s = new Solicitud("pedido 1", TipoSolicitud.Barata, 10, 15, 1);
Console.WriteLine($"--- Procesando Solicitud: {s.Descripcion} (Tipo: {s.Tipo}, Cantidad: {s.Cantidad}) ---");
p.Procesar(s);

Console.WriteLine("\nProcesando Solicitud 2");

Solicitud s2 = new Solicitud("pedido 2", TipoSolicitud.Barata, 35, 15, 5);
p.Procesar(s2);

Console.WriteLine("\nProcesando Solicitud 3");

Solicitud s3 = new Solicitud("pedido 3", TipoSolicitud.Normal, 5, 15, 5);
p.Procesar(s3);

