namespace AstroNovaControl.Models;

public class Spaceship
{
    public int Id { get; set; } // Mi ID de nave
    
    public string Name { get; set; } = string.Empty; // El nombre que le puse a mi nave
    
    public string Model { get; set; } = string.Empty; // Qué modelo de nave es
    
    public int CrewCapacity { get; set; } // Capacidad de personas (número entero)
    
    public string Status { get; set; } = "Operational"; // Cómo está la nave ahora

    // Lista de misiones donde se usa esta nave
    public List<Mission> Missions { get; set; } = new();
}