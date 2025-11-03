namespace Server.DTOs
{
    public class RespostaDto
    {
        public int PerguntaId { get; set; }
        public int? OpcaoId { get; set; }
        public string RespostaTexto { get; set; }
        public int? RespostaValor { get; set; }
    }
}
