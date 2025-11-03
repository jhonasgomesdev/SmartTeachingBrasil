namespace Server.DTOs.Export
{
    public class AlunoExportDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Cidade { get; set; }
        public DateTime DataNascimento { get; set; }
        public List<HistoricoExportDto> HistoricosEscolares { get; set; } = new();
        public List<QuestionarioExportDto> Questionarios { get; set; } = new();
    }
}