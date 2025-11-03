namespace Server.DTOs.Export
{
    public class HistoricoExportDto
    {
        public int Id { get; set; }
        public string Serie { get; set; }
        public int Ano { get; set; }
        public List<ItemHistoricoExportDto> Itens { get; set; } = new();
    }
}