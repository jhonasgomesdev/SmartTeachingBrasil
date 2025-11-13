namespace Server.DTOs.Export
{
    public class PredictionResponseDto
    {
        public List<CursoRecomendadoDto> CursosRecomendados { get; set; }
        public string Modelo { get; set; }
    }
}
