using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

public interface IMidtransService
{
    Task<SnapResponse> CreateTransaction(object requestData);
}

public class MidtransService : IMidtransService
{
    private readonly HttpClient _httpClient;
    private readonly string _serverKey;
    private readonly string _baseUrl;

    public MidtransService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        
        // Server key
        _serverKey = config["Midtrans:ServerKey"];
        
        // Base Url
        _baseUrl = "https://app.sandbox.midtrans.com";

        // Setup Authorization header
        var authBytes = Encoding.UTF8.GetBytes(_serverKey + ":");
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));
    }

    public async Task<SnapResponse> CreateTransaction(object request)
    {
        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{_baseUrl}/snap/v1/transactions", content);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Midtrans API Error: {body}");

        return JsonConvert.DeserializeObject<SnapResponse>(body);
    }
}

public class SnapResponse
{
    public string Token { get; set; }
    public string Redirect_url { get; set; }
}