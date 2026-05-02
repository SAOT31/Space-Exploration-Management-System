namespace AstroNovaControl.Models;

public class Astronaut
{
    public int Id { get; set; } // Mi identificador único en la tabla
    
    public string FirstName { get; set; } = string.Empty; // Guardo mi nombre aquí
    
    public string LastName { get; set; } = string.Empty; // Guardo mi apellido aquí
    
    public string Rank { get; set; } = "Rookie"; // Mi rango: novato, piloto o comandante
    
    public int ExperienceHours { get; set; } // Mis horas de vuelo acumuladas

    // Lista de misiones donde he participado
    public List<Mission> Missions { get; set; } = new();
}