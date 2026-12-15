using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace CodeInvention.CuriosityLab.Infrastructure.Services
{
    public class CaptchaService : ICaptchaService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<CaptchaService> _logger;
        private readonly HttpClient _httpClient;

        public CaptchaService(IConfiguration configuration, ILogger<CaptchaService> logger, HttpClient httpClient)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<bool> VerifyAsync(string token, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            try
            {
                var secret = _configuration["Captcha:SecretKey"];

                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["secret"] = secret,
                    ["response"] = token
                });

                using var response = await _httpClient.PostAsync("recaptcha/api/siteverify", content, cancellationToken);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<CaptchaVerifyResult>(cancellationToken: cancellationToken);

                if (result == null || !result.Success)
                {
                    _logger.LogWarning("Captcha verification failed: {Errors}", result?.ErrorCodes != null ? string.Join(", ", result.ErrorCodes) : "unknown");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to verify captcha token");
                return false;
            } 
        }

        private class CaptchaVerifyResult
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("error-codes")]
            public string[]? ErrorCodes { get; set; }
        }
    }
}
