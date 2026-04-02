namespace ONPE_tarea.Models
{
    public class Votos
    {
        public int? Id { get; set; }
        public string? Detalle { get; set; }
        public int TotalVotos { get; set; }
        public string PTotalVotos { get; set; }
        public int TotalAusentes { get; set; }
        public string PTotalAusentes { get; set; }
        public int ElectoresHabiles { get; set; }

    }
}
