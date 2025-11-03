namespace Server.DTOs
{
    public class QuestionarioCreateDto
    {
        public int AlunoId { get; set; }
        public string Tipo { get; set; } // "MBTI", "VOCACIONAL"
    }

    public class QuestionarioResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public string Descricao { get; set; }
        public int AlunoId { get; set; }
        public DateTime DataCriacao { get; set; }
        public List<PerguntaDto> Perguntas { get; set; }
    }
}
