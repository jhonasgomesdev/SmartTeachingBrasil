using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

public class PredictionService
{
    private readonly HttpClient _http;
    private readonly ILogger<PredictionService> _logger;

    public PredictionService(HttpClient http, ILogger<PredictionService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<(int label, double probability)> PredictAsync(double mediaNota, int qtdDisciplinas)
    {
        try
        {
            var payload = new { media_nota = mediaNota, qtd_disciplinas = qtdDisciplinas };
            var resp = await _http.PostAsJsonAsync("/predict", payload);

            resp.EnsureSuccessStatusCode();

            var obj = await resp.Content.ReadFromJsonAsync<PredictionResponseDto>();
            if (obj == null)
                throw new InvalidOperationException("Resposta do modelo inválida.");

            return (obj.PredictedLabel, obj.Probability);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao chamar serviço de predição Python.");
            // fallback: retorna uma predição neutra para não travar o fluxo
            return (label: -1, probability: 0.0);
        }
    }

    private class PredictionResponseDto
    {
        public int PredictedLabel { get; set; }
        public double Probability { get; set; }
    }
}