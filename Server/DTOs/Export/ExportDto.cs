namespace Server.DTOs.Export
{
    public class AlunoExportDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Cidade { get; set; }
        public DateTime DataNascimento { get; set; }

        public List<HistoricoExportDto> HistoricosEscolares { get; set; }
        public List<QuestionarioExportDto> Questionarios { get; set; }
    }

    public class HistoricoExportDto
    {
        public int Id { get; set; }
        public string Serie { get; set; }
        public int Ano { get; set; }
        public List<ItemHistoricoExportDto> Itens { get; set; }
    }

    public class ItemHistoricoExportDto
    {
        public string Disciplina { get; set; }
        public string AreaConhecimento { get; set; }
        public decimal Nota { get; set; }
        public decimal Frequencia { get; set; }
    }

    public class QuestionarioExportDto
    {
        public string Tipo { get; set; }
        public string Nome { get; set; }
        public List<ItemQuestionarioExportDto> Itens { get; set; }
    }

    public class ItemQuestionarioExportDto
    {
        public string Pergunta { get; set; }
        public string Resposta { get; set; }
        public int? Valor { get; set; }
    }
}
