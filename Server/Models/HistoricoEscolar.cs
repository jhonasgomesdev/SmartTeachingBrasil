namespace Server.Models
{
    public class HistoricoEscolar
    {
        public int Id { get; set; }
        public DateTime Ano { get; set; }
        public string Serie { get; set; }

        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; }
        public ICollection<ItemHistorico> ItensHistorico { get; set; }
    }
}
