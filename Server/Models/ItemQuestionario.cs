namespace Server.Models
{
    public class ItemQuestionario
    {
        public int Id { get; set; }
        public int Sequencial { get; set; }
        public DateTime DataResposta { get; set; }

        public int QuestionarioId { get; set; }
        public Questionario Questionario { get; set; }
        public int PerguntaId { get; set; }
        public Pergunta Pergunta { get; set; }
        public int? OpcaoId { get; set; }
        public Opcao Opcao { get; set; }

        
        public string? RespostaTexto { get; set; }
        public int? RespostaValor { get; set; }
    }
}
