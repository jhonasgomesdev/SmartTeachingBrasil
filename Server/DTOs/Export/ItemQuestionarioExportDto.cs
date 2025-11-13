namespace Server.DTOs.Export
{
    public class ItemQuestionarioExportDto
    {
        public int Id { get; set; }
        public int Sequencial { get; set; }
        public DateTime DataResposta { get; set; }
        public int? RespostaValor { get; set; }
        public string RespostaTexto { get; set; }

        public PerguntaExportDto Pergunta { get; set; }
        public OpcaoExportDto Opcao { get; set; }
    }
}