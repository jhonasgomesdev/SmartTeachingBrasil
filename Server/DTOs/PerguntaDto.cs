namespace Server.DTOs
{
    public class PerguntaDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public List<OpcaoDto> Opcoes { get; set; } = new List<OpcaoDto>();
    }
}
