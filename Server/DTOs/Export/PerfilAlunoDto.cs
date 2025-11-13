namespace Server.DTOs.Export
{
    public class PerfilAlunoDto
    {
        public int AlunoId { get; set; }
        public double EI { get; set; }
        public double SN { get; set; }
        public double TF { get; set; }
        public double JP { get; set; }
        public double PerfilMbti { get; set; }
        public double PerfilVocacional { get; set; }
        public string AreaVocacionalPredominante { get; set; } = string.Empty;
    }
}
