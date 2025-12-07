using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Domain.Concrete.Common;

namespace YAffiliate.Infrastructure.Security;

public class GoogleRecaptchaValidator : ICaptchaValidator
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public GoogleRecaptchaValidator(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<bool> ValidateAsync(string? token, string ipAddress, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var secret = _config["Captcha:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret))
            return false;

        var values = new Dictionary<string, string>
        {
            { "secret", secret },
            { "response", token },
            { "remoteip", ipAddress }
        };

        var content = new FormUrlEncodedContent(values);

        var response = await _http.PostAsync(
            "https://www.google.com/recaptcha/api/siteverify",
            content, ct);

        if (!response.IsSuccessStatusCode)
            return false;

        var verification = await response.Content.ReadFromJsonAsync<RecaptchaResponse>(cancellationToken: ct);

        return verification?.Success ?? false;
    }
}
