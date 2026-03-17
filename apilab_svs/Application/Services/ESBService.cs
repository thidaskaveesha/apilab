using apilab_svs.Application.Interfaces;
using System.Text;
using System.Text.Json;

using apilab_svs.Domain.Entities;

namespace apilab_svs.Application.Services
{
    public class ESBService : IESBService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        // Use the HttpClient injected by AddHttpClient
        public ESBService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<ExecuteApiResponse> ExecuteApiAsync(ExecuteApiRequest request, Api apiRecord)
        {
            if (request == null || apiRecord == null)
                return new ExecuteApiResponse { Status = "Error", Message = "Invalid request or API not found" };

            try
            {
                var baseUrl = _configuration["ESBLink"];
                var url = $"{baseUrl}{apiRecord.Resource}";
                var method = apiRecord.Method.ToUpper();

                if (method == "GET")
                {
                    // To support GET, we must parse the JsonElement to a query string.
                    if (request.Parameters.ValueKind == JsonValueKind.Object)
                    {
                        var queryParams = new List<string>();
                        foreach (var prop in request.Parameters.EnumerateObject())
                        {
                            queryParams.Add($"{Uri.EscapeDataString(prop.Name)}={Uri.EscapeDataString(prop.Value.ToString() ?? "")}");
                        }
                        if (queryParams.Any())
                        {
                            url += $"?{string.Join("&", queryParams)}";
                        }
                    }
                }

                var httpRequest = new HttpRequestMessage(new HttpMethod(method), url);

                var finalApiKey = string.IsNullOrWhiteSpace(request.ApiKey) ? apiRecord.ApiKey : request.ApiKey;
                if (!string.IsNullOrEmpty(finalApiKey))
                    httpRequest.Headers.Add("api_key", finalApiKey);

                if (method != "GET")
                {
                    var jsonContent = JsonSerializer.Serialize(request.Parameters);
                    httpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                }

                var response = await _httpClient.SendAsync(httpRequest);
                //response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<object>(content) ?? content;

                return new ExecuteApiResponse
                {
                    Status = "Success",
                    Data = data,
                    Message = "Request executed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ExecuteApiResponse
                {
                    Status = "Error",
                    Message = $"ESB call failed: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}