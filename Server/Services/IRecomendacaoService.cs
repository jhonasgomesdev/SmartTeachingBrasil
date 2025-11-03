using Server.DTOs;
using Server.Models;

namespace Server.Services
{
    public interface IRecomendacaoService
    {
        Task<List<CursoRecomendadoDto>> GerarRecomendacoesAsync(Aluno aluno);
    }
}
