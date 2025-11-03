namespace Server.Models
{
    public class Disciplina
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime Ano { get; set; }
        public string AreaConhecimento { get; set; }

        public ICollection<ItemHistorico> ItensHistorico { get; set; }
    }
}
