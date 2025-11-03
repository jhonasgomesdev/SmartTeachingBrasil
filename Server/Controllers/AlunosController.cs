using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Server.Data;
using Server.DTOs;
using Server.Models;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private readonly IAppDbContext _context;
        private readonly ILogger<AlunosController> _logger;

        public AlunosController(IAppDbContext context, ILogger<AlunosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<AlunoResponseDto>> Create(AlunoCreateDto dto)
        {
            var aluno = new Aluno
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                DataNascimento = dto.DataNascimento.ToUniversalTime(),
                Cidade = dto.Cidade,
                DataCadastro = DateTime.UtcNow
            };

            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            var response = new AlunoResponseDto
            {
                Id = aluno.Id,
                Nome = aluno.Nome,
                Email = aluno.Email,
                DataNascimento = aluno.DataNascimento,
                Cidade = aluno.Cidade,
                DataCadastro = aluno.DataCadastro
            };

            _logger.LogInformation("Aluno criado com ID {Email}", response.Email);

            return CreatedAtAction(nameof(GetById), new { id = aluno.Id }, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AlunoResponseDto>> GetById(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null) return NotFound();

            return Ok(new AlunoResponseDto
            {
                Id = aluno.Id,
                Nome = aluno.Nome,
                Email = aluno.Email,
                DataNascimento = aluno.DataNascimento,
                Cidade = aluno.Cidade,
                DataCadastro = aluno.DataCadastro
            });
        }
    }
}
