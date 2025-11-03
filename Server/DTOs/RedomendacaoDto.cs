namespace Server.DTOs
{
    public class RecomendacaoResponseDto
    {
        public int AlunoId { get; set; }
        public List<CursoRecomendadoDto> CursosRecomendados { get; set; }
        public DateTime DataRecomendacao { get; set; }
    }
}
