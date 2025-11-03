namespace Server.Models
{
    public class ItemHistorico
    {
        public int Id { get; set; }
        public int Sequencial { get; set; }
        public decimal Nota { get; set; }
        public decimal Frequencia { get; set; }
        public string Situacao { get; set; }

        public int HistoricoEscolarId { get; set; }
        public HistoricoEscolar HistoricoEscolar { get; set; }
        public int DisciplinaId { get; set; }
        public Disciplina Disciplina { get; set; }
    }
}
