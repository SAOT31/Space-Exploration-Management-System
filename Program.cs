using AstroNovaControl.Data; // Importo la conexion a la base de datos
using AstroNovaControl.Models; // Importo las clases que sirven de moldes
using Microsoft.EntityFrameworkCore; // Herramienta para traer datos de otras tablas relacionadas

// Inicializo la conexion con la base de datos. 'using' libera la memoria al cerrar el programa.
using var db = new AppDbContext();

// Esta variable controla si el bucle del menu se sigue ejecutando.
bool exit = false;

// Inicio el bucle principal que mantiene el programa abierto.
while (!exit)
{
    Console.Clear(); // Borro la consola para que el menu siempre este limpio arriba.
    Console.WriteLine("ASTRO-NOVA MISSION CONTROL");
    Console.WriteLine("1. Register Astronaut");
    Console.WriteLine("2. Register Spaceship");
    Console.WriteLine("3. Register Engineer");
    Console.WriteLine("4. Create Mission");
    Console.WriteLine("5. Add Exploration Log");
    Console.WriteLine("6. List Missions");
    Console.WriteLine("7. Exit");
    Console.Write("\nSelect an option: ");

    // Leo la opcion del usuario y evito que el programa falle si el valor es nulo.
    string option = Console.ReadLine() ?? "";

    // Evaluo la opcion para saltar a la funcion correspondiente.
    switch (option)
    {
        case "1":
            AddAstronaut(db); // Llamo a la funcion de astronautas.
            break;
        case "2":
            AddSpaceship(db); // Llamo a la funcion de naves.
            break;
        case "3":
            AddEngineer(db); // Llamo a la funcion de ingenieros.
            break;
        case "4":
            CreateMission(db); // Llamo a la funcion para vincular datos.
            break;
        case "5":
            AddExplorationLog(db); // Llamo a la funcion para reportes de planetas.
            break;
        case "6":
            ListMissions(db); // Llamo a la funcion para ver todo.
            break;
        case "7":
            exit = true; // Cambio el interruptor a verdadero para cerrar el programa.
            break;
    }
}

// Registro de astronautas con validacion inmediata.
void AddAstronaut(AppDbContext context)
{
    Console.Clear();
    Console.WriteLine("Register Astronaut");
    
    Console.Write("First Name: ");
    // Recibo el nombre como texto.
    string fName = Console.ReadLine() ?? "";

    int hours;
    // Bucle para obligar al usuario a meter un numero correcto antes de seguir.
    while (true)
    {
        Console.Write("Experience Hours: ");
        // TryParse intenta convertir el texto a numero. Si sale bien y es mayor a 0, rompe el bucle.
        if (int.TryParse(Console.ReadLine(), out hours) && hours > 0)
        {
            break;
        }
        // Si no es un numero o es menor a 1, muestra este error.
        Console.WriteLine("Invalid! Must be a number greater than 0.");
    }

    // Creo el objeto con los datos y lo añado a la lista de espera de la base de datos.
    context.Astronauts.Add(new Astronaut { FirstName = fName, ExperienceHours = hours });
    // Guardo los cambios fisicamente en el archivo de la base de datos.
    context.SaveChanges(); 
    Console.WriteLine("Astronaut saved successfully! Press any key...");
    Console.ReadKey(); // Pauso para que el usuario lea el mensaje de exito.
}

// Registro de naves con validacion de capacidad.
void AddSpaceship(AppDbContext context)
{
    Console.Clear();
    Console.WriteLine("Register Spaceship");
    
    Console.Write("Ship Name: ");
    string sName = Console.ReadLine() ?? "";

    int capacity;
    // Valido la capacidad justo despues de pedir el dato.
    while (true)
    {
        Console.Write("Crew Capacity: ");
        // La capacidad de la nave no puede ser 0 segun los requisitos.
        if (int.TryParse(Console.ReadLine(), out capacity) && capacity > 0)
        {
            break;
        }
        Console.WriteLine("Invalid! Capacity must be a number greater than 0.");
    }

    // Agrego la nueva nave al contexto de datos.
    context.Spaceships.Add(new Spaceship { Name = sName, CrewCapacity = capacity });
    // Confirmo la grabacion en la base de datos.
    context.SaveChanges();
    Console.WriteLine("Spaceship saved! Press any key...");
    Console.ReadKey();
}

// Registro de ingenieros con validacion de años.
void AddEngineer(AppDbContext context)
{
    Console.Clear();
    Console.WriteLine("Register Engineer");
    
    Console.Write("First Name: ");
    string eName = Console.ReadLine() ?? "";

    int years;
    // Valido los años de experiencia para que no sean negativos.
    while (true)
    {
        Console.Write("Experience Years: ");
        // Aqui permito 0 años (novato), pero no numeros menores a 0.
        if (int.TryParse(Console.ReadLine(), out years) && years >= 0)
        {
            break;
        }
        Console.WriteLine("Invalid! Experience cannot be negative.");
    }

    // Inserto el ingeniero en la tabla correspondiente.
    context.Engineers.Add(new Engineer { FirstName = eName, ExperienceYears = years });
    // Escribo el cambio en la base de datos.
    context.SaveChanges();
    Console.WriteLine("Engineer saved! Press any key...");
    Console.ReadKey();
}

// Creacion de misiones uniendo IDs de otras tablas.
void CreateMission(AppDbContext context)
{
    Console.Clear();
    Console.WriteLine("New Mission");
    Console.Write("Mission Name: ");
    string mName = Console.ReadLine() ?? "";

    // Muestro la lista de astronautas para que el usuario elija uno por su ID.
    Console.WriteLine("\nAvailable Astronauts:");
    var astros = context.Astronauts.ToList(); // Traigo todos los registros a una lista.
    foreach (var a in astros) Console.WriteLine($"ID: {a.Id} | Name: {a.FirstName}");
    
    Console.Write("Select Astronaut ID: ");
    // Convierto el ID escrito a numero entero para guardarlo.
    int aId = int.Parse(Console.ReadLine() ?? "0");

    // Muestro las naves guardadas para elegir el ID de la nave.
    Console.WriteLine("\nAvailable Ships:");
    var ships = context.Spaceships.ToList();
    foreach (var s in ships) Console.WriteLine($"ID: {s.Id} | Name: {s.Name}");
    
    Console.Write("Select Spaceship ID: ");
    int sId = int.Parse(Console.ReadLine() ?? "0");

    // Guardo la mision vinculando los dos IDs que el usuario selecciono.
    context.Missions.Add(new Mission { MissionName = mName, AstronautId = aId, SpaceshipId = sId });
    context.SaveChanges();
    Console.WriteLine("Mission successfully created! Press any key...");
    Console.ReadKey();
}

// Registro de hallazgos para una mision especifica.
void AddExplorationLog(AppDbContext context)
{
    Console.Clear();
    Console.WriteLine("New Exploration Log");
    
    // Primero listo las misiones para saber a cual le voy a poner el reporte.
    var missions = context.Missions.ToList();
    foreach (var m in missions) Console.WriteLine($"ID: {m.Id} | Mission: {m.MissionName}");
    
    Console.Write("\nSelect Mission ID: ");
    int mId = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Destination Planet: ");
    string planet = Console.ReadLine() ?? "";
    
    Console.Write("Discovery Description: ");
    string desc = Console.ReadLine() ?? "";

    // Vinculo este reporte con el ID de la mision elegida.
    context.ExplorationLogs.Add(new ExplorationLog { DestinationPlanet = planet, Description = desc, MissionId = mId });
    context.SaveChanges();
    Console.WriteLine("Log saved to the mission! Press any key...");
    Console.ReadKey();
}

// Listado de misiones con datos de tablas relacionadas.
void ListMissions(AppDbContext context)
{
    Console.Clear();
    // Uso '.Include' para que C# traiga los datos del astronauta y la nave de sus propias tablas (Join).
    var missions = context.Missions
        .Include(m => m.AssignedAstronaut)
        .Include(m => m.AssignedSpaceship)
        .ToList();

    if (missions.Count == 0)
    {
        Console.WriteLine("No missions found in the system.");
    }
    else
    {
        foreach (var m in missions)
        {
            // El signo '?' sirve para que si el objeto esta vacio, el programa no se detenga por error.
            Console.WriteLine($"Mission: {m.MissionName}");
            Console.WriteLine($"-> Pilot: {m.AssignedAstronaut?.FirstName} | Ship: {m.AssignedSpaceship?.Name}");
            Console.WriteLine("--------------------------------");
        }
    }
    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
}