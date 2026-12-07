using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Stackd.Services
{
    /// <summary>
    /// Author: AC 991786295
    /// Infrastructure class that talks to Google's Gemini API over HTTP. It only knows how to send a prompt
    /// and get JSON back; what to ask and what the answer means stays in the business logic.
    /// </summary>
    public class GeminiLlmService : ILlmServices
    {
        /// <summary>App settings: the Gemini model name and API key (both under "Gemini" in appsettings.json).</summary>
        private readonly IConfiguration _config;

        /// <summary>One shared HttpClient, because creating one per request can run out of sockets.</summary>
        private static readonly HttpClient _http = new();

        /// <summary>
        /// Constructor injection of the configuration.
        /// </summary>
        /// <param name="config">The app configuration holding Gemini:Model and Gemini:ApiKey.</param>
        public GeminiLlmService(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// Calls Gemini's generateContent endpoint in JSON mode and returns the answer text.
        /// </summary>
        /// <param name="prompt">The full prompt text.</param>
        /// <param name="responseSchema">The JSON schema Gemini must follow.</param>
        /// <returns>Gemini's answer as a JSON string.</returns>
        public async Task<string> GenerateJsonAsync(string prompt, object responseSchema)
        {
            var body = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } },
                //JSON mode + schema so the answer can be parsed reliably instead of scraped from prose
                generationConfig = new { responseMimeType = "application/json", responseSchema }
            };

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"https://generativelanguage.googleapis.com/v1beta/models/{_config["Gemini:Model"]}:generateContent")
            {
                Content = JsonContent.Create(body)
            };
            //the key goes in a header, not the URL, so it never shows up in logs of request URLs
            request.Headers.Add("x-goog-api-key", _config["Gemini:ApiKey"]);

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            //Gemini wraps its answer: candidates[0].content.parts[0].text holds the JSON as a string
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return json.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "[]";
        }
    }
}
