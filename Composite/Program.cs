using System;
using System.Collections.Generic;
using System.Linq;

namespace Composite
{
    class Program
    {
        static void Main(string[] args)
        {
            Componente basico = CrearPaquete("Básico", 100, 50, 200, 80);
            Componente intermedio = CrearPaquete("Intermedio", 200, 100, 400, 160);
            Componente alto = CrearPaquete("Alto", 300, 150, 600, 300);

            Console.WriteLine("Selecciona un paquete:");
            Console.WriteLine("1. Básico");
            Console.WriteLine("2. Intermedio");
            Console.WriteLine("3. Alto");

            int opcion = int.Parse(Console.ReadLine());

            Componente paqueteSeleccionado = null;

            switch (opcion)
            {
                case 1: paqueteSeleccionado = basico; break;
                case 2: paqueteSeleccionado = intermedio; break;
                case 3: paqueteSeleccionado = alto; break;
                default:
                    Console.WriteLine("Opción inválida");
                    return;
            }

            List<Componente> seleccionados = new List<Componente>();
            int total = 0;

            Console.WriteLine($"\nEntraste al paquete: {paqueteSeleccionado.Nombre}\n");

            foreach (var categoria in paqueteSeleccionado.ObtenerHijo())
            {
                Console.WriteLine($"Selecciona un {categoria.Nombre}:");

                var opciones = categoria.ObtenerHijo().ToList();

                for (int i = 0; i < opciones.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {opciones[i].Nombre} - ${opciones[i].ObtenerTamaño}");
                }

                int seleccion = int.Parse(Console.ReadLine());

                var elegido = opciones[seleccion - 1];

                seleccionados.Add(elegido);
                total += elegido.ObtenerTamaño;

                Console.WriteLine($"Elegiste: {elegido.Nombre}\n");
            }

            
            Console.WriteLine("\n RESUMEN DE COMPRA:\n");

            int iCategoria = 0;
            foreach (var categoria in paqueteSeleccionado.ObtenerHijo())
            {
                var elegido = seleccionados[iCategoria];

                Console.WriteLine($"{categoria.Nombre}: {elegido.Nombre} - ${elegido.ObtenerTamaño}");

                iCategoria++;
            }

            Console.WriteLine($"\n TOTAL A PAGAR: ${total}");

            Console.ReadLine();
        }

        //Método para crear paquetes
        static Componente CrearPaquete(string nombre, int precioMonitor, int precioRam, int precioCPU, int precioDisco)
        {
            Componente paquete = new Directorio(nombre);

            
            Componente monitor = new Directorio("Monitor");
            monitor.AgregarHijo(new Archivo("LG", precioMonitor));
            monitor.AgregarHijo(new Archivo("HP", precioMonitor + 20));
            monitor.AgregarHijo(new Archivo("Dell", precioMonitor + 50));

            
            Componente ram = new Directorio("RAM");
            ram.AgregarHijo(new Archivo("Samsung", precioRam));
            ram.AgregarHijo(new Archivo("Intel", precioRam + 20));
            ram.AgregarHijo(new Archivo("Kingston", precioRam + 40));

            
            Componente cpu = new Directorio("Procesador");
            cpu.AgregarHijo(new Archivo("Intel", precioCPU));
            cpu.AgregarHijo(new Archivo("AMD", precioCPU + 50));
            cpu.AgregarHijo(new Archivo("Ryzen", precioCPU + 80));

            
            Componente disco = new Directorio("Disco Duro");
            disco.AgregarHijo(new Archivo("Samsung", precioDisco));
            disco.AgregarHijo(new Archivo("Toshiba", precioDisco + 30));
            disco.AgregarHijo(new Archivo("Steren", precioDisco + 60));

            paquete.AgregarHijo(monitor);
            paquete.AgregarHijo(ram);
            paquete.AgregarHijo(cpu);
            paquete.AgregarHijo(disco);

            return paquete;
        }
    }
}