using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Server.DTOs;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PredictionService
{
    private readonly HttpClient _http;
    private readonly ILogger<PredictionService> _logger;
    private readonly OlapDbContext _olapContext;

    public PredictionService(HttpClient http, ILogger<PredictionService> logger, OlapDbContext olapContext)
    {
        _http = http;
        _logger = logger;
        _olapContext = olapContext;
    }

    public async Task<List<CursoRecomendadoDto>> PredictAsync(
        int alunoId,
        double mediaExatas, double mediaHumanas, double mediaBiologicas,
        double perfilMbti, double perfilVocacional)
    {
        try
        {
            // ============================================================
            // 🔹 Busca o perfil MBTI e Vocacional real do aluno no OLAP
            // ============================================================
            var perfil = await _olapContext.FatoPerfis
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.AlunoId == alunoId);

            if (perfil == null)
                throw new InvalidOperationException($"Perfil não encontrado no OLAP para o aluno {alunoId}");

            // ============================================================
            // 🧮 Cálculo das novas features derivadas (usadas no modelo v2)
            // ============================================================
            double mediaGlobal = Math.Round((mediaExatas + mediaHumanas + mediaBiologicas) / 3, 3);
            double difExatasHumanas = Math.Round(mediaExatas - mediaHumanas, 3);
            double difExatasBio = Math.Round(mediaExatas - mediaBiologicas, 3);
            double difHumanasBio = Math.Round(mediaHumanas - mediaBiologicas, 3);

            // ============================================================
            // 🚀 Monta o payload completo para o modelo Python v2
            // ============================================================
            var payload = new
            {
                media_exatas = mediaExatas,
                media_humanas = mediaHumanas,
                media_biologicas = mediaBiologicas,
                E_I = perfil.EI,
                S_N = perfil.SN,
                T_F = perfil.TF,
                J_P = perfil.JP,
                perfil_mbti = perfil.PerfilMbti,
                perfil_vocacional = perfil.PerfilVocacional,
                media_global = mediaGlobal,
                dif_exatas_humanas = difExatasHumanas,
                dif_exatas_bio = difExatasBio,
                dif_humanas_bio = difHumanasBio
            };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });

            _logger.LogInformation("📤 Enviando payload ao modelo Python v2: {json}", json);

            // ============================================================
            // 🔗 Chamada do serviço FastAPI v2
            // ============================================================
            var resp = await _http.PostAsync("http://127.0.0.1:8001/predict",
                new StringContent(json, Encoding.UTF8, "application/json"));

            var responseBody = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException($"Erro na resposta do modelo Python: {responseBody}");

            // ============================================================
            // 📥 Lê o retorno do modelo v2
            // ============================================================
            var result = JsonSerializer.Deserialize<PredictionResponseV2Dto>(responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (result == null)
                throw new InvalidOperationException("Resposta do modelo Python inválida.");

            _logger.LogInformation("🎯 Predição recebida: {Label} (Confiança: {Conf})",
                result.PredictedLabel, result.Confidence);

            return result.CursosRecomendados ?? new List<CursoRecomendadoDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao chamar serviço de predição Python para aluno {id}", alunoId);

            // Fallback padrão — garante que a API não quebre
            return new List<CursoRecomendadoDto>
            {
                new CursoRecomendadoDto
                {
                    Nome = "Curso Indefinido",
                    Area = "Desconhecida",
                    Score = 0.0,
                    Justificativa = "Falha ao obter predição do modelo Python."
                }
            };
        }
    }
}

// ============================================================
// 🔹 DTO compatível com o modelo Python v2
// ============================================================
public class PredictionResponseV2Dto
{
    public string PredictedLabel { get; set; }
    public double Confidence { get; set; }
    public List<CursoRecomendadoDto> CursosRecomendados { get; set; }
}