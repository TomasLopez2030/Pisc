public class PlanificacionDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int? SerieId { get; set; }
    public string Cliente { get; set; } = "";
    public string DiaSemana { get; set; } = "";
    public string Frecuencia { get; set; } = "";
    public bool Activa { get; set; }
}