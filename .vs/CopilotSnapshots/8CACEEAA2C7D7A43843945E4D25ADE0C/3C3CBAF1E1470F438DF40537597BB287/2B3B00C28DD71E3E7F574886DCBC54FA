using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

// Data Transfer Objects (DTOs) for JSON Serialization/Deserialization
// These classes map to the JSON structure expected by and received from n8n.

/// <summary>Represents the request payload sent to n8n: {"question": "..."}</summary>
public class WebhookRequest
{
 public string question { get; set; }
}

/// <summary>Represents the inner data part of the response: {"answer": "..."}</summary>
public class ResponseData
{
 public string answer { get; set; }
}

/// <summary>Represents the full response received from n8n: {"status": "success", "data": {...}}</summary>
public class WebhookResponse
{
 public string status { get; set; }
 public ResponseData data { get; set; }
}

/// <summary>
/// Service class to handle communication with the user's n8n workflow.
/// This should be registered for Dependency Injection (DI) in Program.cs/Startup.cs
/// </summary>
public class GeminiN8nService
{
 // Default webhook URL; can be overridden by configuration or environment variable N8N_WEBHOOK_URL
 private readonly string N8N_WEBHOOK_URL = "https://osama2112.app.n8n.cloud/webhook/llm-webhook";
 private readonly HttpClient _httpClient;
 private readonly IConfiguration _config;

 // HttpClient and IConfiguration are injected via DI
 public GeminiN8nService(HttpClient httpClient, IConfiguration config)
 {
 _httpClient = httpClient;
 _config = config;
 }

 /// <summary>
 /// Sends a question to the n8n workflow and retrieves the AI's answer.
 /// Supports optional authentication via configuration or environment variables:
 /// - `N8N_AUTH_HEADER`: full auth header value (e.g. "Bearer <token>" or "Basic <creds>")
 /// - `N8N_API_KEY`: if set, will be used as a Bearer token
 /// - `N8N_BASIC_USERNAME` and `N8N_BASIC_PASSWORD`: used for Basic auth
 /// These values may be set in `appsettings.json`, `appsettings.Development.json`, user secrets, or environment variables.
 /// </summary>
 /// <param name="question">The user's query.</param>
 /// <returns>The generated answer text or an error message.</returns>
 public async Task<string> GetAnswerFromAI(string question)
 {
 var requestBody = new WebhookRequest { question = question };
 var jsonPayload = JsonSerializer.Serialize(requestBody);

 var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

 try
 {
 // Allow overriding the webhook URL via configuration or environment variable for safety
 var webhookUrl = _config["N8N_WEBHOOK_URL"] ?? Environment.GetEnvironmentVariable("N8N_WEBHOOK_URL") ?? N8N_WEBHOOK_URL;

 // Debug: show what will be sent (avoid logging secrets)
 Console.WriteLine($"[DEBUG] Sending POST to: {webhookUrl}");
 Console.WriteLine($"[DEBUG] JSON payload: {jsonPayload}");

 using var request = new HttpRequestMessage(HttpMethod.Post, webhookUrl)
 {
 Content = content
 };

 // Read possible auth settings from configuration or environment (do not hardcode secrets)
 var authHeader = _config["N8N_AUTH_HEADER"] ?? Environment.GetEnvironmentVariable("N8N_AUTH_HEADER");
 var apiKey = _config["N8N_API_KEY"] ?? Environment.GetEnvironmentVariable("N8N_API_KEY");
 var basicUser = _config["N8N_BASIC_USERNAME"] ?? Environment.GetEnvironmentVariable("N8N_BASIC_USERNAME");
 var basicPass = _config["N8N_BASIC_PASSWORD"] ?? Environment.GetEnvironmentVariable("N8N_BASIC_PASSWORD");

 if (!string.IsNullOrWhiteSpace(authHeader))
 {
 // Expect format: "Scheme value" e.g. "Bearer ey..." or "Basic dGVzdDpwYXNz"
 var idx = authHeader.IndexOf(' ');
 if (idx >0)
 {
 var scheme = authHeader.Substring(0, idx).Trim();
 var val = authHeader.Substring(idx +1).Trim();
 request.Headers.Authorization = new AuthenticationHeaderValue(scheme, val);
 }
 else
 {
 // Fallback: treat entire string as token with Bearer scheme
 request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authHeader);
 }
 }
 else if (!string.IsNullOrWhiteSpace(apiKey))
 {
 request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
 }
 else if (!string.IsNullOrWhiteSpace(basicUser) || !string.IsNullOrWhiteSpace(basicPass))
 {
 // Use empty string for missing values to avoid nulls
 basicUser ??= string.Empty;
 basicPass ??= string.Empty;
 var creds = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{basicUser}:{basicPass}"));
 request.Headers.Authorization = new AuthenticationHeaderValue("Basic", creds);
 }

 //1. Send POST request to the n8n webhook
 var response = await _httpClient.SendAsync(request);

 // Read full response body for debugging
 var responseBody = await response.Content.ReadAsStringAsync();
 Console.WriteLine($"[DEBUG] Response status: {(int)response.StatusCode} {response.StatusCode}");
 Console.WriteLine($"[DEBUG] Response body: {responseBody}");

 response.EnsureSuccessStatusCode();

 //2. Read and process the JSON response from n8n
 var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
 var webhookResponse = JsonSerializer.Deserialize<WebhookResponse>(responseBody, options);

 //3. Extract the final answer based on the expected JSON structure
 if (webhookResponse?.status == "success" && webhookResponse.data?.answer != null)
 {
 return webhookResponse.data.answer;
 }
 else
 {
 // This message indicates a successful connection but an issue with n8n's final JSON response format.
 return "Error: Could not parse AI response or the n8n status was not 'success'.";
 }
 }
 catch (HttpRequestException e)
 {
 // This message indicates a network or4xx/5xx error from n8n (or connectivity issue).
 return $"Communication Error (n8n/Gemini): Could not connect to the webhook. Check the URL and n8n status. Details: {e.Message}";
 }
 catch (JsonException)
 {
 // This message indicates the response body from n8n was malformed JSON.
 return "Error: Received invalid JSON format from n8n.";
 }
 }
}