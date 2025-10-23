using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Services.Interfaces;
using Newtonsoft.Json.Linq;
using System.Buffers.Text;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.AccessControl;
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

    public async Task<FlowerIdentificationListResponse> IdentifyFlowerAsync(string imageBase64)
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
                return new FlowerIdentificationListResponse(
                 Success: false,
                 Message: $"Error: {responseString}",
                 Plants: new()
             );

            }

            var data = Newtonsoft.Json.Linq.JObject.Parse(responseString);

            //verifier si la plante est detectee
            var isPlant = data["result"]?["is_plant"]?["binary"]?.ToObject<bool>() ?? false;
            var probability = data["result"]?["is_plant"]?["probability"]?.ToObject<double>() ?? 0.0;

            if (!isPlant || probability < 0.5) 
            {
                return new FlowerIdentificationListResponse(
                       Success: false,
                       Message: "No plant identified, please take another picture",
                       Plants: new()
                   );
            }

            var suggestions = data["result"]?["classification"]?["suggestions"];
            if (suggestions == null || !suggestions.Any())
            {
                return new FlowerIdentificationListResponse(
                    Success: false,
                    Message: "No plant identified, please take another picture",
                    Plants: new()
                );
            }

            var plants = new List<FlowerIdentificationResponse>();
            foreach (var suggestion in suggestions)
            {
                var plantScientificName = suggestion["name"]?.ToString();
                var plantProbability = suggestion["probability"]?.ToObject<double>() ?? 0.0;
                var similarImage = suggestion["similar_images"]?.FirstOrDefault()?["url"]?.ToString();
                var plantName = await FetchPerenualCommonName(NormalizePlantName( plantScientificName));

                plants.Add(new FlowerIdentificationResponse(
                    Probability: plantProbability,
                    ScientificName: plantScientificName,
                    SimilarImages: similarImage,
                    PlantName: plantName
                ));
            }

            return new FlowerIdentificationListResponse(
                Success: true,
                Message: "Success",
                Plants: plants
            );
        }
        catch (Exception ex)
        {
            return new FlowerIdentificationListResponse(
               Success: false,
               Message: $"Error: {ex.Message}",
               Plants: new()
             );
        }
    }
    public async Task<FlowerDetailResponse> GetPlantDetailsAsync(FlowerIdentificationResponse plant)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(plant.ScientificName))
                return null;

            var plantScientificName = NormalizePlantName(plant.ScientificName);
            var plantInfo = await GetPlantBookInfoAsync(plantScientificName);
            var wikiSummary = await FetchWikipediaSummary(plantScientificName);

            return new FlowerDetailResponse(
                PlantName: plant.PlantName,
                ScientificName: plant.ScientificName,
                SimilarImages: plant.SimilarImages,
                Message: wikiSummary,
                Category: plantInfo.Category,
                MinTemp: plantInfo.MinTemp,
                MaxTemp: plantInfo.MaxTemp,
                MinSoilMoist: plantInfo.MinSoilMoist,
                MaxSoilMoist: plantInfo.MaxSoilMoist,
                MinEnvHumid: plantInfo.MinEnvHumid,
                MaxEnvHumid: plantInfo.MaxEnvHumid,
                MinLightLux: plantInfo.MinLightLux,
                MaxLightLux: plantInfo.MaxLightLux
            );
        }
        catch (Exception ex)
        {
            return new FlowerDetailResponse(
                PlantName: plant.PlantName,
                ScientificName: plant.ScientificName,
                SimilarImages: plant.SimilarImages,
                Message: $"Error: {ex.Message}",
                Category: null,
                MinTemp: null,
                MaxTemp: null,
                MinSoilMoist: null,
                MaxSoilMoist: null,
                MinEnvHumid: null,
                MaxEnvHumid: null,
                MinLightLux: null,
                MaxLightLux: null);

        }
        
    }
    

    public async Task<FlowerIdentificationListResponse> GetPlantSearchedAsync(string searchedName)
    {
        try
        {
            var researchedPlant = await FetchPerenualNames(NormalizePlantName(searchedName));
            if (researchedPlant == null || !researchedPlant.Any())
                return new FlowerIdentificationListResponse
                (
                    Success : false,
                    Message : "No plants found for the searched name",
                    Plants : new()
                );
            return new FlowerIdentificationListResponse
            (
                Success : true,
                Message : "Plants found successfully",
                Plants : researchedPlant
            );
        }
        catch (Exception ex)
        {
            return new FlowerIdentificationListResponse
            (
                Success : false,
                Message : "No plants found for the searched name",
                Plants: new()
            );
        }
    }


    private async Task<PlantBookDetailsResponse> GetPlantBookInfoAsync(string scientificName)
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
            var result = new PlantBookDetailsResponse(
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

    private async Task<List<FlowerIdentificationResponse>> FetchPerenualNames(string researchedName)
    {
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FloraGuideApp/1.0");

        var flowers = new List<FlowerIdentificationResponse>();

        try
        {
            string listUrl = $"https://www.perenual.com/api/v2/species-list?key={_perenualApiKey}&q={Uri.EscapeDataString(researchedName)}";

            for (int attempt = 0; attempt < 3; attempt++)
            {
                var listResp = await _httpClient.GetAsync(listUrl);

                // Gestion du 429
                if (listResp.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    if (listResp.Headers.TryGetValues("Retry-After", out var values) &&
                        int.TryParse(values.FirstOrDefault(), out int seconds))
                    {
                        await Task.Delay(TimeSpan.FromSeconds(seconds));
                    }
                    else
                    {
                        await Task.Delay((int)Math.Pow(2, attempt) * 1000);
                    }
                    continue;
                }

                // Arrête les tentatives si OK
                if (listResp.IsSuccessStatusCode)
                {
                    var listJson = await listResp.Content.ReadAsStringAsync();
                    var listData = JObject.Parse(listJson);
                    var speciesArray = listData["data"] as JArray;

                    _logger.LogInformation("Perenual species count: {count}", speciesArray?.Count ?? 0);

                    if (speciesArray == null || !speciesArray.Any())
                        return new List<FlowerIdentificationResponse>();

                    foreach (var species in speciesArray)
                    {
                        var commonName = species["common_name"]?.ToString();
                        var scientificName = "";
                        var sciToken = species["scientific_name"];
                        if (sciToken != null)
                        {
                            if (sciToken.Type == JTokenType.Array)
                            {
                                // prend le premier élément de l'array
                                scientificName = sciToken.First?.ToString() ?? "";
                            }
                            else
                            {
                                scientificName = sciToken.ToString();
                            }
                        }
                            var imageUrl = string.Empty;

                            var defaultImageToken = species["default_image"];
                            if (defaultImageToken != null && defaultImageToken.Type == JTokenType.Object)
                            {
                                imageUrl = defaultImageToken["regular_url"]?.ToString() ?? "";
                                if (string.IsNullOrWhiteSpace(imageUrl))
                                {
                                    imageUrl = defaultImageToken["original_url"]?.ToString() ?? "";
                                }
                            }

                            // Filtrage basique (optionnel)
                            if (string.IsNullOrWhiteSpace(commonName) && string.IsNullOrWhiteSpace(scientificName))
                                continue;

                            flowers.Add(new FlowerIdentificationResponse(
                                Probability: -1,
                                ScientificName: scientificName ?? "Unknown",
                                SimilarImages: imageUrl ?? "",
                                PlantName: commonName ?? "Unknown"
                            ));
                        }

                        break; // sortie de la boucle si succès
                    }
              
                else
                {
                    _logger.LogWarning("Perenual API returned {statusCode}", listResp.StatusCode);
                }
            }

            return flowers; // toujours retourner une liste, jamais null
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Perenual data");
            return new List<FlowerIdentificationResponse>(); // jamais null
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