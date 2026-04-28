using ATS_AI.Abstract;
using ATS_AI.DTOs;
using Microsoft.Build.Framework;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace ATS_AI.Service
{
    public class GeminiAIService : IGeminiService
    {
        private readonly IPdfService _pdfService;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;


        public GeminiAIService(IPdfService pdfService, HttpClient httpClient, IConfiguration configuration)
        {
            _pdfService = pdfService;
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<GeminiResponseDto> AnalayzeAI(string filepath, string jobdescription, string jobtitle, List<string> requiredSkills)
        {
            var pdfresult = await _pdfService.ExtractFromPdf(filepath);
            if (!pdfresult.IsSuccess || string.IsNullOrEmpty(pdfresult.Text))
            {
                throw new Exception("CV dosyası okunamadı. Lütfen geçerli bir PDF/DOC yükleyin.");
            }

            var apikey = _configuration["GeminiApiService:ApiKey"];
            var baseUrl = _configuration["GeminiApiService:BaseUrl"];

            if (string.IsNullOrWhiteSpace(apikey) || string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new Exception("Gemini API yapılandırması eksik. appsettings.json dosyasını kontrol edin.");
            }

            string url = baseUrl + apikey;
            var body = new
            {
                system_instruction = new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = $@"
                Sen bir İnsan Kaynakları (İK) Uzmanı ve Teknik Analistsin. 
                Aşağıdaki CV içeriğini, belirtilen iş ilanı detaylarına göre analiz et.
                
                İŞ BAŞLIĞI: {jobtitle}
                İŞ TANIMI: {jobdescription}
                ARANAN YETENEKLER: {string.Join(", ", requiredSkills)}

                ADAY CV İÇERİĞİ:
                {pdfresult.Text}

                Değerlendirme Kriterleri:
                1. Teknik yeteneklerin ilandakilerle eşleşme oranı.
                2. Deneyim süresi ve uygunluğu.
                3. Eksik olan kritik yetenekler.

                YANITI SADECE VE SADECE AŞAĞIDAKİ JSON FORMATINDA DÖNDÜR:
                {{
                  ""AI_Score"": 0-100 arası sayı,
                  ""AI_Feedback"": ""Kısa ve öz değerlendirme metni"",
                  ""MissingSkills"": [""Eksik 1"", ""Eksik 2""]
                }}",
                         }
                    }
                },
                contents = new[]
                {
                    new
                    {
                        role ="user",
                        parts = new []
                        {
                            new
                            {
                                text = $"Job:\n{jobdescription}\n Cv:\n{pdfresult.Text}"
                            }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.2,
                    responseMimeType = "application/json"
                }


          

            };

            var json = JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsync(url, content);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Gemini API'ye bağlanılamadı. İnternet bağlantınızı kontrol edin. Detay: {ex.Message}");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Gemini API isteği zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();

                // Gemini API hata mesajını parse et
                string geminiMessage = string.Empty;
                try
                {
                    var errorJson = System.Text.Json.JsonDocument.Parse(errorBody);
                    geminiMessage = errorJson.RootElement
                        .GetProperty("error")
                        .GetProperty("message")
                        .GetString() ?? string.Empty;
                }
                catch { /* parse edilemezse ham body'yi kullan */ }

                var detail = string.IsNullOrEmpty(geminiMessage) ? errorBody : geminiMessage;
                throw new Exception($"Gemini API hatası ({(int)response.StatusCode} {response.StatusCode}): {detail}");
            }

            var resultjson = await response.Content.ReadFromJsonAsync<JsonElement>();

            var raw = resultjson.GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text").GetString();

            if (string.IsNullOrWhiteSpace(raw))
            {
                throw new Exception("Gemini API geçerli bir yanıt döndürmedi.");
            }

            return JsonConvert.DeserializeObject<GeminiResponseDto>(raw)
                ?? throw new Exception("Gemini yanıtı DTO'ya dönüştürülemedi.");
        }
    }
}
