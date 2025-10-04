using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Services.Interfaces;
using Newtonsoft.Json.Linq;
using System.Buffers.Text;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FloraGuide.API.Services.Implementations;

public class FlowerIdentificationService : IFlowerIdentificationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string _plantIdApiKey;
    private readonly string _plantbookApiKey;
    private readonly string _perenualApiKey;
    private readonly ILogger<FlowerIdentificationService> _logger;

    public FlowerIdentificationService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<FlowerIdentificationService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _plantIdApiKey = configuration["PlantId:ApiKey"] 
            ?? throw new InvalidOperationException("PlantId API Key not configured");
        _plantbookApiKey = configuration["Plantbook:ApiKey"]
           ?? throw new InvalidOperationException("plantbook API Key not configured");
        _perenualApiKey = configuration["Perenual:ApiKey"]
           ?? throw new InvalidOperationException("Perenual API Key not configured");
    }

    public async Task<FlowerIdentificationResponse> IdentifyFlowerAsync(string imageBase64)
    {
        try
        {
            var requestBody = new
            {
                api_key = _plantIdApiKey,
                images = new[] { imageBase64 },
                similar_images = true, 
            };

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.plant.id/v3/identification", content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new FlowerIdentificationResponse(
                Success: false,
                PlantName: null,
                Probability: null,
                ScientificName: null,
                SimilarImages: null,
                Message: $"Error:{responseString}",
                Category: null,
                MinTemp: null,
                MaxTemp: null,
                MinSoilMoist: null,
                MaxSoilMoist: null,
                MinEnvHumid: null,
                MaxEnvHumid: null,
                MinLightLux: null,
                MaxLightLux: null
            );
            }

            var data = Newtonsoft.Json.Linq.JObject.Parse(responseString);

            //verifier si la plante est detectee
            var isPlant = data["result"]?["is_plant"]?["binary"]?.ToObject<bool>() ?? false;
            var probability = data["result"]?["is_plant"]?["probability"]?.ToObject<double>() ?? 0.0;

            if (!isPlant || probability < 0.5) 
            {
                return new FlowerIdentificationResponse(
                     Success: false,
                     PlantName: null,
                     Probability: 0,
                     ScientificName: null,
                     SimilarImages: null,
                     Message: $"Error: no plant identified",
                     Category: null,
                    MinTemp: null,
                    MaxTemp: null,
                    MinSoilMoist: null,
                    MaxSoilMoist: null,
                    MinEnvHumid: null,
                    MaxEnvHumid: null,
                    MinLightLux: null,
                    MaxLightLux: null
                );
            }

            var suggestions = data["result"]?["classification"]?["suggestions"];
            if (suggestions == null || !suggestions.Any())
            {
                return new FlowerIdentificationResponse(
                     Success: false,
                     PlantName: null,
                     Probability: 0,
                     ScientificName: null,
                     SimilarImages: null,
                     Message: $"Error: no plant identified",
                     Category: null,
                    MinTemp: null,
                    MaxTemp: null,
                    MinSoilMoist: null,
                    MaxSoilMoist: null,
                    MinEnvHumid: null,
                    MaxEnvHumid: null,
                    MinLightLux: null,
                    MaxLightLux: null
                );
            }

            var firstSuggestion = suggestions.First();
            var plantScientificName = firstSuggestion["name"]?.ToString();
            var plantProbability = firstSuggestion["probability"]?.ToObject<double>() ?? 0.0;
            var similarImage = firstSuggestion["similar_images"]?.FirstOrDefault()?["url"]?.ToString();

            if (plantScientificName == null)
            {
                return new FlowerIdentificationResponse(
                     Success: false,
                     PlantName: null,
                     Probability: 0,
                     ScientificName: null,
                     SimilarImages: null,
                     Message: $"Error: no plant identified , scientific name null",
                     Category: null,
                    MinTemp: null,
                    MaxTemp: null,
                    MinSoilMoist: null,
                    MaxSoilMoist: null,
                    MinEnvHumid: null,
                    MaxEnvHumid: null,
                    MinLightLux: null,
                    MaxLightLux: null
                );
            }
           
            plantScientificName=NormalizePlantName(plantScientificName);
            var plantDetails = await GetPlantInfoAsync(plantScientificName);
            var wikiSummary = await FetchWikipediaSummary(plantScientificName);
            var commonName = await FetchPerenualCommonName(plantScientificName);



            return new FlowerIdentificationResponse(
                Success: true,
                PlantName: commonName,
                Probability: plantProbability,
                ScientificName:plantScientificName,
                SimilarImages: similarImage,
                Message: wikiSummary,
                Category: plantDetails?.Category,
                MinTemp: plantDetails?.MinTemp,
                MaxTemp: plantDetails?.MaxTemp,
                MinSoilMoist: plantDetails?.MinSoilMoist,
                MaxSoilMoist: plantDetails?.MaxSoilMoist,
                MinEnvHumid: plantDetails?.MinEnvHumid,
                MaxEnvHumid: plantDetails?.MaxEnvHumid,
                MinLightLux: plantDetails?.MinLightLux,
                MaxLightLux: plantDetails?.MaxLightLux
            );
        }
        catch (Exception ex)
        {
            return new FlowerIdentificationResponse(
                Success: false,
                PlantName: null,
                Probability: null,
                ScientificName: null,
                SimilarImages: null,
                Message: $"Error: {ex.Message}",
                Category: null,
                MinTemp: null,
                MaxTemp: null,
                MinSoilMoist: null,
                MaxSoilMoist: null,
                MinEnvHumid: null,
                MaxEnvHumid: null,
                MinLightLux: null,
                MaxLightLux: null


            );
        }
    }

    private async Task<PlantDetailsResponse> GetPlantInfoAsync(string scientificName)
    {

        try
        {

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", _plantbookApiKey);


            // get the PID from the scientific name
            string searchUrl = $"https://open.plantbook.io/api/v1/plant/search?alias={Uri.EscapeDataString(scientificName)}&limit=1";
            var searchResponse = await _httpClient.GetAsync(searchUrl);

            if (!searchResponse.IsSuccessStatusCode)
                throw new Exception($"Erreur lors de la recherche: {searchResponse.ReasonPhrase}");

            var searchContent = await searchResponse.Content.ReadAsStringAsync();
            using JsonDocument searchJson = JsonDocument.Parse(searchContent);
            var firstPlant = searchJson.RootElement.GetProperty("results")[0];
            string pid = firstPlant.GetProperty("pid").GetString();

            //get the plant details using the PID
            string detailUrl = $"https://open.plantbook.io/api/v1/plant/detail/{Uri.EscapeDataString(pid)}/";
      
            var detailResponse = await _httpClient.GetAsync(detailUrl);

            if (!detailResponse.IsSuccessStatusCode)
                throw new Exception($"Erreur lors de la récupération des détails: {detailResponse.ReasonPhrase}");

            var detailContent = await detailResponse.Content.ReadAsStringAsync();

            using JsonDocument detailJson = JsonDocument.Parse(detailContent);
            var data = detailJson.RootElement;

            // 3️⃣ Mapper les champs sur l'objet PlantInfo
            var result = new PlantDetailsResponse(
                Alias: data.GetProperty("alias").GetString(),
                Category: data.GetProperty("category").GetString(),
                DisplayPid: data.GetProperty("display_pid").GetString(),
                MinTemp: data.GetProperty("min_temp").GetDouble(),
                MaxTemp: data.GetProperty("max_temp").GetDouble(),
                MinSoilMoist: data.GetProperty("min_soil_moist").GetDouble(),
                MaxSoilMoist: data.GetProperty("max_soil_moist").GetDouble(),
                MinEnvHumid: data.GetProperty("min_env_humid").GetDouble(),
                MaxEnvHumid: data.GetProperty("max_env_humid").GetDouble(),
                MinLightLux: data.GetProperty("min_light_lux").GetDouble(),
                MaxLightLux: data.GetProperty("max_light_lux").GetDouble(),
                CommonName: data.TryGetProperty("common_names", out var commonNames) && commonNames.GetArrayLength() > 0
                    ? string.Join(", ", commonNames.EnumerateArray().Select(cn => cn.GetString()))
                    : null
            );


            return result;
        }
        catch
        {
            return null;
        }
    }

    private async Task<string> FetchWikipediaSummary(string scientificName)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FlowerApp/1.0 (student app; mail: heha25@student.bth.se)");
            string url = $"https://en.wikipedia.org/api/rest_v1/page/summary/{Uri.EscapeDataString(scientificName)}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var data = JObject.Parse(json);

            // Le résumé principal
            string extract = data["extract"]?.ToString();
            return extract;
        }
        catch
        {
            return null;
        }
    }
    
    private async Task<String> FetchPerenualCommonName(string scientificName)
    {
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FloraGuideApp/1.0");

        try
        {
            string listUrl = $"https://www.perenual.com/api/v2/species-list?key={_perenualApiKey}&q={Uri.EscapeDataString(scientificName)}";

            for (int attempt = 0; attempt < 3; attempt++)
            {
                var listResp = await _httpClient.GetAsync(listUrl);

                if (listResp.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    // si l’API renvoie un header Retry-After, respecte-le
                    if (listResp.Headers.TryGetValues("Retry-After", out var values))
                    {
                        if (int.TryParse(values.FirstOrDefault(), out int seconds))
                            await Task.Delay(TimeSpan.FromSeconds(seconds));
                    }
                    else
                    {
                        // sinon, backoff exponentiel
                        await Task.Delay((int)Math.Pow(2, attempt) * 1000);
                    }
                    continue;
                }

                if (!listResp.IsSuccessStatusCode) return null;

                var listJson = await listResp.Content.ReadAsStringAsync();
                var listData = JObject.Parse(listJson);
                var speciesArray = listData["data"] as JArray;
                _logger.LogInformation("Perenual species count: {count}", speciesArray?.Count ?? 0);

                if (speciesArray == null || !speciesArray.Any()) return null;

                var common_name= speciesArray.First["common_name"]?.ToString();
                return common_name;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
    
    string NormalizePlantName(string name)
    {
        // Remplacer les tirets par des espaces
        string normalized = name.Replace("-", " ");

        // Supprimer accents
        normalized = normalized.Normalize(NormalizationForm.FormD);
        normalized = Regex.Replace(normalized, @"\p{Mn}", "");

        // Trim et minuscule
        normalized = normalized.Trim().ToLowerInvariant();

        return normalized;
    }

}