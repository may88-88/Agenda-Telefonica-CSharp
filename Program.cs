Contacto[] agenda = new Contacto[10];
int cantidad = 0;
int opcion;

do
{
    Console.WriteLine("\n=== AGENDA TELEFONICA ===");
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Mostrar");
    Console.WriteLine("3. Buscar");
    Console.WriteLine("4. Salir");
    Console.Write("Seleccione una opcion: ");

    opcion = Convert.ToInt32(Console.ReadLine() ?? "0");

    if (opcion == 1)
    {
        if (cantidad < agenda.Length)
        {
            agenda[cantidad] = new Contacto();

            Console.Write("Nombre: ");
            agenda[cantidad].Nombre = Console.ReadLine() ?? "";

            Console.Write("Telefono: ");
            agenda[cantidad].Telefono = Console.ReadLine() ?? "";

            cantidad++;

            Console.WriteLine("Contacto guardado correctamente.");
        }
        else
        {
            Console.WriteLine("La agenda esta llena. No se pueden agregar mas contactos.");
        }
    }

    else if (opcion == 2)
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay contactos registrados.");
        }
        else
        {
            Console.WriteLine("\n=== LISTA DE CONTACTOS ===");

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Contacto " + (i + 1));
                Console.WriteLine("Nombre: " + agenda[i].Nombre);
                Console.WriteLine("Telefono: " + agenda[i].Telefono);
                Console.WriteLine("-------------------------");
            }
        }
    }

    else if (opcion == 3)
    {
        Console.Write("Ingrese el nombre del contacto: ");
        string buscar = Console.ReadLine() ?? "";

        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (agenda[i].Nombre.ToLower() == buscar.ToLower())
            {
                Console.WriteLine("\nContacto encontrado:");
                Console.WriteLine("Nombre: " + agenda[i].Nombre);
                Console.WriteLine("Telefono: " + agenda[i].Telefono);

                encontrado = true;
            }
        }

        if (encontrado == false)
        {
            Console.WriteLine("El contacto no existe.");
        }
    }

    else if (opcion == 4)
    {
        Console.WriteLine("Saliendo de la agenda...");
    }

    else
    {
        Console.WriteLine("Opcion incorrecta. Intente nuevamente.");
    }

} while (opcion != 4);

Console.WriteLine("Programa finalizado.");