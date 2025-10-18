namespace Examen_1_Ejercicio_2
{
    using System;

    namespace AgendaPro
    {
        public class Program
        {
            // Clase Persona
            public class Persona
            {
                public int Id { get; set; }
                public string Nombre { get; set; }
                public string Telefono { get; set; }

                public Persona(int id, string nombre, string telefono)
                {
                    Id = id;
                    Nombre = nombre;
                    Telefono = telefono;
                }
            }

            // Clase Cita
            public class Cita
            {
                public int PersonalId { get; set; }
                public string Fecha { get; set; }
                public string Descripcion { get; set; }

                public Cita(int personalId, string fecha, string descripcion)
                {
                    PersonalId = personalId;
                    Fecha = fecha;
                    Descripcion = descripcion;
                }
            }

            static void Main(string[] args)
            {
                List<Persona> personas = new List<Persona>();
                List<Cita> citas = new List<Cita>();
                bool continuar = true;

                while (continuar)
                {
                    Console.Clear();
                    Console.WriteLine("PyME AgendaPro");
                    Console.WriteLine("1. Registrar persona");
                    Console.WriteLine("2. Listar personas");
                    Console.WriteLine("3. Crear cita");
                    Console.WriteLine("4. Listar citas por persona");
                    Console.WriteLine("5. Mostrar todas las citas");
                    Console.WriteLine("6. Salir");
                    Console.Write("Seleccione una opción: ");
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            RegistrarPersona(personas);
                            break;
                        case "2":
                            ListarPersonas(personas);
                            break;
                        case "3":
                            CrearCita(personas, citas);
                            break;
                        case "4":
                            ListarCitasPorPersona(citas);
                            break;
                        case "5":
                            MostrarTodasLasCitas(citas);
                            break;
                        case "6":
                            continuar = false;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            Console.ReadKey();
                            break;
                    }
                }
            }

            static void RegistrarPersona(List<Persona> personas)
            {
                Console.Clear();
                Console.WriteLine("Registrar Persona");
                int id;
                while (true)
                {
                    Console.Write("Id: ");
                    try
                    {
                        id = Convert.ToInt32(Console.ReadLine());
                        if (personas.Exists(p => p.Id == id))
                        {
                            Console.WriteLine("Id ingresado ya existe, digite el Id correcto.");
                        }
                        else break;
                    }
                    catch
                    {
                        Console.WriteLine("Por favor ingrese un valor numérico correcto.");
                    }
                }

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Teléfono: ");
                string telefono = Console.ReadLine();

                personas.Add(new Persona(id, nombre, telefono));
                Console.WriteLine("\nSe agrega paciente correctamente. Presione una tecla para continuar");
                Console.ReadKey();
            }

            static void ListarPersonas(List<Persona> personas)
            {
                Console.Clear();
                Console.WriteLine("Lista de Personas");
                Console.WriteLine("Id\tNombre\tTeléfono");
                foreach (var p in personas)
                    Console.WriteLine($"{p.Id}\t{p.Nombre}\t{p.Telefono}");

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

            static void CrearCita(List<Persona> personas, List<Cita> citas)
            {
                Console.Clear();
                Console.WriteLine("Crear Cita");
                int personalId;
                Console.Write("Ingrese el Id de la persona: ");

                try
                {
                    personalId = Convert.ToInt32(Console.ReadLine());
                    if (!personas.Exists(p => p.Id == personalId))
                    {
                        Console.WriteLine("El Id ingresado no se encuentra registrado.");
                    }
                    else
                    {
                        Console.Write("Fecha (ej. 18/10/2025): ");
                        string fecha = Console.ReadLine();

                        Console.Write("Descripción: ");
                        string descripcion = Console.ReadLine();

                        citas.Add(new Cita(personalId, fecha, descripcion));
                        Console.WriteLine("La cita fue creada correctamente.");
                    }
                }
                catch
                {
                    Console.WriteLine("Id incorrecto.");
                }

                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }

            static void ListarCitasPorPersona(List<Cita> citas)
            {
                Console.Clear();
                Console.Write("Ingrese el Id del personal: ");
                try
                {
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("PersonalId\tFecha\tDescripción");

                    foreach (var c in citas)
                    {
                        if (c.PersonalId == id)
                            Console.WriteLine($"{c.PersonalId}\t{c.Fecha}\t{c.Descripcion}");
                    }
                }
                catch
                {
                    Console.WriteLine("Ingrese un valor válido.");
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

            static void MostrarTodasLasCitas(List<Cita> citas)
            {
                Console.Clear();
                Console.WriteLine("Todas las Citas");
                Console.WriteLine("PersonalId\tFecha\tDescripción");

                foreach (var c in citas)
                    Console.WriteLine($"{c.PersonalId}\t{c.Fecha}\t{c.Descripcion}");

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

}
