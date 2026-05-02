namespace AstroNovaControl.Models;

public class Engineer
{
    public int Id { get; set; } // Mi ID único como ingeniero
    
    public string FirstName { get; set; } = string.Empty; // Guardo mi nombre aquí
    
    public string LastName { get; set; } = string.Empty; // Guardo mi apellido aquí
    
    public string Specialty { get; set; } = string.Empty; // Mi área (propulsión, IA, etc.)
    
    public int ExperienceYears { get; set; } // Mis años de experiencia (sin decimales)
}