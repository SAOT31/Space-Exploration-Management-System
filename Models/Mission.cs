namespace AstroNovaControl.Models;

public class Mission
{
    public int Id { get; set; } // ID único de la misión
    
    public string MissionName { get; set; } = string.Empty; // El nombre del proyecto
    
    public DateTime LaunchDate { get; set; } // Fecha y hora del lanzamiento
    
    public string Status { get; set; } = "Planned"; // Estado: Planned, In Progress, etc.

    // Unión con el Astronauta
    public int AstronautId { get; set; } // El número del astronauta asignado
    public Astronaut? AssignedAstronaut { get; set; } // El astronauta completo

    // Unión con la Nave
    public int SpaceshipId { get; set; } // El número de la nave asignada
    public Spaceship? AssignedSpaceship { get; set; } // La nave completa

    // Lista de reportes que se generen en esta misión
    public List<ExplorationLog> ExplorationLogs { get; set; } = new();
}