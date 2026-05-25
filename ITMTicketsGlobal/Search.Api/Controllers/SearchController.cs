using Microsoft.AspNetCore.Mvc;

namespace Search.Api.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase
    {
        private readonly ILogger<SearchController> _logger;

        // Simulamos un catálogo precargado de eventos con sus descripciones de "vibe" conceptual
        private static readonly List<EventVibe> EventCatalog = new()
        {
            new EventVibe { Id = 1, Title = "Festival de los Dos Mundos - Rock Stage", Sede = "Medellín", Description = "Música pesada, guitarras distorsionadas, pogo, energía alta y adrenalina con amigos.", VibeVector = new[] { 0.95f, 0.10f, 0.05f } },
            new EventVibe { Id = 2, Title = "Noche de Gala - Piano & Orquesta Filarmónica", Sede = "Madrid", Description = "Ambiente sofisticado, música clásica instrumental melancólica, relajante y culta.", VibeVector = new[] { 0.05f, 0.90f, 0.20f } },
            new EventVibe { Id = 3, Title = "Electro Techno Open Air", Sede = "Medellín", Description = "Luces parpadeantes, sintetizadores, fiesta electrónica bailable hasta el amanecer, rave de ritmo constante.", VibeVector = new[] { 0.80f, 0.05f, 0.85f } },
            new EventVibe { Id = 4, Title = "Acústico Íntimo de Guitarras Folk", Sede = "Madrid", Description = "Concierto tranquilo, canciones acústicas, voz suave, ambiente cálido y bohemio.", VibeVector = new[] { 0.15f, 0.75f, 0.40f } }
        };

        public SearchController(ILogger<SearchController> logger)
        {
            _logger = logger;
        }

        [HttpGet("vibe")]
        public IActionResult SearchByVibe([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest(new { Message = "La consulta de búsqueda no puede estar vacía." });
            }

            _logger.LogInformation("Procesando consulta semántica de IA: '{Query}'", query);

            // 1. Simulación de Conversión de Texto a Embedding 
            float[] queryVector = new float[3];
            string lowerQuery = query.ToLower();

            if (lowerQuery.Contains("brincar") || lowerQuery.Contains("pogo") || lowerQuery.Contains("rock") || lowerQuery.Contains("amigos"))
            {
                queryVector = new[] { 0.90f, 0.15f, 0.10f };
            }
            else if (lowerQuery.Contains("tranquilo") || lowerQuery.Contains("piano") || lowerQuery.Contains("clásica") || lowerQuery.Contains("guitarra"))
            {
                queryVector = new[] { 0.10f, 0.85f, 0.30f };
            }
            else if (lowerQuery.Contains("fiesta") || lowerQuery.Contains("bailar") || lowerQuery.Contains("techno") || lowerQuery.Contains("luces"))
            {
                queryVector = new[] { 0.75f, 0.10f, 0.90f };
            }
            else
            {
                queryVector = new[] { 0.50f, 0.50f, 0.50f };
            }

            _logger.LogInformation("Vector de Embedding generado por IA: [{v1}, {v2}, {v3}]", queryVector[0], queryVector[1], queryVector[2]);

            var searchResults = EventCatalog
                .Select(e => new
                {
                    e.Id,
                    e.Title,
                    e.Sede,
                    e.Description,
                    ScoreMatch = CalculateCosineSimilarity(queryVector, e.VibeVector)
                })
                .Where(r => r.ScoreMatch > 0.60)
                .OrderByDescending(r => r.ScoreMatch)
                .ToList();

            _logger.LogInformation("Búsqueda semántica finalizada. Encontrados {Count} eventos que coinciden con el 'vibe'.", searchResults.Count);

            return Ok(new
            {
                QueryProcesada = query,
                Metodo = "IA Semántica - Vectores de Proximidad",
                Resultados = searchResults
            });
        }

        private static double CalculateCosineSimilarity(float[] vectorA, float[] vectorB)
        {
            double dotProduct = 0.0;
            double normA = 0.0;
            double normB = 0.0;
            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                normA += Math.Pow(vectorA[i], 2);
                normB += Math.Pow(vectorB[i], 2);
            }
            if (normA == 0.0 || normB == 0.0) return 0.0;
            return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }
    }

    public class EventVibe
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Sede { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public float[] VibeVector { get; set; } = Array.Empty<float>();
    }
}