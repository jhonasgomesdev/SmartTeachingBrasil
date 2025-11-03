namespace Server.Models
{
    public class Pergunta
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }

        public ICollection<Opcao> Opcoes { get; set; }
        public ICollection<ItemQuestionario> ItensQuestionario { get; set; }
    }
}
