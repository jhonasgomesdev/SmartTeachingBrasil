namespace Server.DTOs
{
    public class ResponderQuestionarioDto
    {
        public int QuestionarioId { get; set; }
        public List<RespostaDto> Respostas { get; set; }
    }
}
