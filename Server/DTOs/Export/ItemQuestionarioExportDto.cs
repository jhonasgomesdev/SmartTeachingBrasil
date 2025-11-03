namespace Server.DTOs.Export
{
    public class ItemQuestionarioExportDto
    {
        public int PerguntaId { get; set; }
        public string Pergunta { get; set; }
        public int? OpcaoId { get; set; }
        public string RespostaTexto { get; set; }
        public int? RespostaValor { get; set; }
        public DateTime DataResposta { get; set; }
    }
}