namespace Server.Models
{
    public class Opcao
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public int Valor { get; set; }

        public int PerguntaId { get; set; }
        public Pergunta Pergunta { get; set; }
        public ICollection<ItemQuestionario> ItensQuestionario { get; set; }
    }
}
