using LunchCouponSystem.Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Text;
using System.Text.Json;
using Microsoft.Identity.Client;

namespace LunchCouponSystem.Infrastructure.Services;
public class EmailService : IEmailService
{
    private readonly IConfigurationSection _emailSettingSection;

    public EmailService(IConfiguration config)
    {
        _emailSettingSection = config.GetSection("EmailSetting");

    }



    public async Task SendEmailAsync(string content, string emailAddress)
    {
        var accessToken = await GetAccessTokenAsync();

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var emailPayload = new
        {
            message = new
            {
                subject = _emailSettingSection["Subject"],
                body = new
                {
                    contentType = "HTML",
                    content
                },
                toRecipients = new[]
                {
                    new
                    {
                        emailAddress = new
                        {
                            address = emailAddress
                        }
                    }
                }
            },
            saveToSentItems = "true"
        };

        var jsonPayload = JsonSerializer.Serialize(emailPayload);

        var response = await httpClient.PostAsync(
            $"https://graph.microsoft.com/v1.0/users/{_emailSettingSection["FromAddress"]}/sendMail",
            new StringContent(jsonPayload, Encoding.UTF8, "application/json"));

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Log.Error($"Failed to send email on {emailAddress}: {response.StatusCode} - {error}");
            throw new Exception($"Failed to send email: {response.StatusCode} - {error}");
        }
        else
        {
            Log.Information($"Email sent on {emailAddress}: {response.StatusCode}");
        }
    }

    private async Task<string> GetAccessTokenAsync()
    {
        var app = ConfidentialClientApplicationBuilder
            .Create(_emailSettingSection["ClientId"])
            .WithClientSecret(_emailSettingSection["ClientSecret"])
            .WithAuthority(new Uri($"https://login.microsoftonline.com/{_emailSettingSection["TenantId"]}"))
            .Build();

        var scopes = new[] { "https://graph.microsoft.com/.default" };
        var result = await app.AcquireTokenForClient(scopes).ExecuteAsync();
        return result.AccessToken;
    }
}

