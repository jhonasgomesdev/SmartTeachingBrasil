using System.ComponentModel.DataAnnotations;

namespace Server.DTOs
{
    public class AlunoCreateDto
    {
        [Required, StringLength(100)]
        public string Nome { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Senha { get; set; }

        [Required]
        public DateTime DataNascimento { get; set; }

        [Required]
        public string Cidade { get; set; }
    }

    public class AlunoResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Cidade { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
