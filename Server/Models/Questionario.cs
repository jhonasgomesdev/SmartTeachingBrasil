namespace Server.Models
{
    public class Questionario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public string Descricao { get; set; }

        public int? AlunoId { get; set; }
        public Aluno Aluno { get; set; }
        public ICollection<ItemQuestionario> ItemQuestionarios { get; set; }
    }
}
