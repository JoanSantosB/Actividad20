using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad20
{
    internal class Program
    {
        class Paciente
        {
            private string nombre;

            public string Nombre
            {
                get { return nombre; }
                set { if(value.Length<3) Console.WriteLine("Error el nombre debe tener al menos 3 caracteres");
                        else nombre = value; }
            }
            private long dpi;
            public long Dpi
            {
                get { return dpi; }
                set
                {
                    if (value.ToString().Length== 13) 
                        dpi = value;
                    else Console.WriteLine("Error el número de DPI debe tener exactamente 13 digitos");
                }
            }
            private long telefono;
            public long Telefono
            {
                get { return telefono; }
                set
                {
                    if (value.ToString().Length == 8) telefono = value;
                    else Console.WriteLine("Error el número de teléfono debe tener exactamente 8 digitos");
                }
            }
            private int edad;
            public int Edad
            {
                get { return edad; }
                set
                {
                    if (value> 0) edad = value;
                    else Console.WriteLine("Error la edad debe ser mayor a 0");
                }
            }
            public Paciente(string nombre, long dpi, long telefono,int edad)
            {
                this.Nombre = nombre;
                this.Dpi = dpi;
                this.Telefono = telefono;
                this.Edad = edad;
            }
            public void MostrarPaciente()
            {
                Console.WriteLine($"Nombre: {nombre} - Dpi: {Dpi} - Telefono: {Telefono} - Edad: {Edad}");
            }
        }
        static void Main(string[] args)
        {
            bool esNombre;
            string nombre;
            do {
                Console.Write("Ingrese un nombre: ");
                nombre=Console.ReadLine();
                if (nombre.Length < 3)
                {
                    esNombre=false;
                }
                else
                {
                    esNombre = true;
                }
            } while (!esNombre);
            bool esDpi;
            long dpi;
            do
            {
                Console.Write("Ingrese du DPI: ");
                esDpi=long.TryParse(Console.ReadLine(),out dpi);
                if (!esDpi)
                {
                    Console.WriteLine("Error solo de permiten números");
                }
                else
                {
                    if (dpi.ToString().Length == 13) esDpi = true;
                    else
                    {
                        Console.WriteLine("Error el número de DPI debe tener exactamente 13 digitos");
                        esDpi = false;
                    }
                }
            } while (!esDpi);
            bool esTelefono;
            long telefono;
            do
            {
                Console.Write("Ingrese su número de teléfono: ");
                esTelefono = long.TryParse(Console.ReadLine(), out telefono);
                if (!esTelefono)
                {
                    Console.WriteLine("Error solo se permiten números");
                }
                else
                {
                    if (telefono.ToString().Length == 8) esTelefono = true;
                    else 
                    { 
                        Console.WriteLine("Error el número de teléfono debe tener exactamente 8 digitos");
                        esTelefono = false;
                    }
                }
            } while (!esTelefono);
            bool esEdad;
            int edad;
            do
            {
                Console.Write("Ingrese su edad: ");
                esEdad = int.TryParse(Console.ReadLine(), out edad);
                if (!esEdad)
                {
                    Console.WriteLine("Error solo se permiten números mayores a 0");
                }
                else
                {
                    if (edad>0) esEdad = true;
                    else
                    {
                        Console.WriteLine("Error la edad debe ser mayor a 0");
                        esEdad = false;
                    }
                }
            } while (!esEdad);
            Paciente paciente = new Paciente(nombre,dpi,telefono,edad); 
            paciente.MostrarPaciente();
        }
    }
}
