namespace AstroNovaControl.Models;

public class ExplorationLog
{
    public int Id { get; set; } // ID de mi reporte
    
    public string DestinationPlanet { get; set; } = string.Empty; // Planeta que visité
    
    public string Description { get; set; } = string.Empty; // Lo que descubrí allá
    
    public string RiskLevel { get; set; } = "Low"; // Riesgo: Low, Medium o High

    // Conexión con la misión (Relación)
    public int MissionId { get; set; } // El número de la misión de este reporte
    public Mission? RelatedMission { get; set; } // Los datos completos de esa misión
}