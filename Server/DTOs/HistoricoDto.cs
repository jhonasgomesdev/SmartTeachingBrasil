namespace Server.DTOs
{
    public class HistoricoCreateDto
    {
        public int AlunoId { get; set; }
        public DateTime Ano { get; set; }
        public string Serie { get; set; }
        public List<ItemHistoricoDto> Itens { get; set; }
    }
}
