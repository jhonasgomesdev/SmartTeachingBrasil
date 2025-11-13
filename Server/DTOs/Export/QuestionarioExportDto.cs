namespace Server.DTOs.Export
{
    public class QuestionarioExportDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }

        public List<ItemQuestionarioExportDto> Itens { get; set; } = new();
    }
}