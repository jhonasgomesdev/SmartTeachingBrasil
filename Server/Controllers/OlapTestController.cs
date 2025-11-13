using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Models;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OlapTestController : ControllerBase
    {
        private readonly OlapDbContext _olap;

        public OlapTestController(OlapDbContext olap)
        {
            _olap = olap;
        }

        // 🔹 Teste de leitura geral
        [HttpGet("fato-perfil")]
        public async Task<IActionResult> GetPerfis()
        {
            try
            {
                var perfis = await _olap.FatoPerfis
                    .OrderBy(f => f.AlunoId)
                    .Take(10)
                    .ToListAsync();

                if (!perfis.Any())
                    return NotFound("Nenhum registro encontrado em fato_perfil.");

                return Ok(new
                {
                    total = perfis.Count,
                    amostra = perfis
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, stack = ex.StackTrace });
            }
        }

        // 🔹 Teste de um aluno específico
        [HttpGet("fato-perfil/{alunoId}")]
        public async Task<IActionResult> GetPerfilByAluno(int alunoId)
        {
            var perfil = await _olap.FatoPerfis.FirstOrDefaultAsync(f => f.AlunoId == alunoId);

            if (perfil == null)
                return NotFound($"Perfil não encontrado para o aluno {alunoId}");

            return Ok(perfil);
        }
    }
}
