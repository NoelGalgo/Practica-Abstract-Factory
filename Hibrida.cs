using System;

namespace AbstractFactoryEducacion
{
    // ================================
    // PRODUCTOS ABSTRACTOS
    // ================================

    public interface IGuia
    {
        void MostrarGuia();
    }

    public interface IExamen
    {
        void AplicarExamen();
    }

    // ================================
    // FÁBRICA ABSTRACTA
    // ================================

    public interface IModalidadFactory
    {
        IGuia CrearGuia();
        IExamen CrearExamen();
    }

    // ================================
    // MODALIDAD PRESENCIAL
    // ================================

    public class GuiaPresencial : IGuia
    {
        public void MostrarGuia()
        {
            Console.WriteLine("Guía en modalidad Presencial.");
        }
    }

    public class ExamenPresencial : IExamen
    {
        public void AplicarExamen()
        {
            Console.WriteLine("Se aplica examen escrito en aula.");
        }
    }

    public class PresencialFactory : IModalidadFactory
    {
        public IGuia CrearGuia()
        {
            return new GuiaPresencial();
        }

        public IExamen CrearExamen()
        {
            return new ExamenPresencial();
        }
    }

    // ================================
    // MODALIDAD VIRTUAL
    // ================================

    public class GuiaVirtual : IGuia
    {
        public void MostrarGuia()
        {
            Console.WriteLine("Guía en modalidad Virtual.");
        }
    }

    public class ExamenVirtual : IExamen
    {
        public void AplicarExamen()
        {
            Console.WriteLine("Se aplica examen en línea.");
        }
    }

    public class VirtualFactory : IModalidadFactory
    {
        public IGuia CrearGuia()
        {
            return new GuiaVirtual();
        }

        public IExamen CrearExamen()
        {
            return new ExamenVirtual();
        }
    }

    // ================================
    // MODALIDAD HÍBRIDA (AGREGADA)
    // ================================

    public class GuiaHibrida : IGuia
    {
        public void MostrarGuia()
        {
            Console.WriteLine("Guía en Modalidad Híbrida (semipresencial).");
        }
    }

    public class ExamenMixto : IExamen
    {
        public void AplicarExamen()
        {
            Console.WriteLine("Se aplica Examen Mixto.");
        }
    }

    public class HibridaFactory : IModalidadFactory
    {
        public IGuia CrearGuia()
        {
            return new GuiaHibrida();
        }

        public IExamen CrearExamen()
        {
            return new ExamenMixto();
        }
    }

    // ================================
    // PROGRAMA PRINCIPAL
    // ================================

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione modalidad:");
            Console.WriteLine("1 - Presencial");
            Console.WriteLine("2 - Virtual");
            Console.WriteLine("3 - Híbrida");

            string opcion = Console.ReadLine();
            IModalidadFactory factory = null;

            switch (opcion)
            {
                case "1":
                    factory = new PresencialFactory();
                    break;
                case "2":
                    factory = new VirtualFactory();
                    break;
                case "3":
                    factory = new HibridaFactory();
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    return;
            }

            IGuia guia = factory.CrearGuia();
            IExamen examen = factory.CrearExamen();

            guia.MostrarGuia();
            examen.AplicarExamen();

            Console.ReadKey();
        }
    }
}
