namespace Server.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Cidade { get; set; }
        public DateTime DataCadastro { get; set; }

        public ICollection<HistoricoEscolar> HistoricosEscolares { get; set; }
        public ICollection<Questionario> Questionarios { get; set; }
    }
}
