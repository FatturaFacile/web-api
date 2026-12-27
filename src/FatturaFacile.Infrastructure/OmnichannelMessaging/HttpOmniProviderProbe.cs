// <copyright file="HttpOmniProviderProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.OmnichannelMessaging;

/// <summary>Checks credentials over HTTPS at the fixed provider addresses. Nothing sent or received is logged.</summary>
/// <param name="clients">The HTTP clients.</param>
/// <param name="options">The provider addresses.</param>
public sealed class HttpOmniProviderProbe(IHttpClientFactory clients, IOptions<OmnichannelOptions> options) : IOmniProviderProbe
{
    /// <summary>The name of the HTTP client.</summary>
    public const string ClientName = "omnichannel-provider";

    private const int MaxErrorLength = 300;

    private static readonly OmniProbeResult Missing = new(Ok: false, Error: "missing_credentials");

    /// <inheritdoc/>
    public Task<OmniProbeResult> TestAsync(OmniProbeAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return account.ChannelType switch
        {
            OmniChannelTypes.WhatsApp => TestWhatsAppAsync(account, cancellationToken),
            OmniChannelTypes.Telegram => TestTelegramAsync(account, cancellationToken),
            OmniChannelTypes.SmsTwilio => TestTwilioAsync(account, cancellationToken),
            OmniChannelTypes.SmsSkebby => TestSkebbyAsync(account, cancellationToken),
            _ => Task.FromResult(TestSwisscom(account)),
        };
    }

    /// <inheritdoc/>
    public Task<OmniProbeResult> RegisterTelegramWebhookAsync(OmniProbeAccount account, Uri callbackUrl, string? secretToken, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(callbackUrl);
        return Value(account, OmniCredentialKeys.BotToken) is { } token
            ? SendAsync(
                () => new HttpRequestMessage(HttpMethod.Post, Telegram(token, "setWebhook"))
                {
                    Content = JsonContent.Create(new { url = callbackUrl.AbsoluteUri, secret_token = secretToken, allowed_updates = new[] { "message", "callback_query" } }),
                },
                account,
                telegram: true,
                cancellationToken)
            : Task.FromResult(Missing);
    }

    private static string? Value(OmniProbeAccount account, string key) =>
        account.Credentials.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    /// <summary>Swisscom has no read-only endpoint: the credentials are only checked for presence.</summary>
    /// <param name="account">The account.</param>
    /// <returns>The outcome.</returns>
    private static OmniProbeResult TestSwisscom(OmniProbeAccount account) =>
        Value(account, OmniCredentialKeys.ApiKey) is null || Value(account, OmniCredentialKeys.ApiSecret) is null ? Missing : new OmniProbeResult(Ok: true);

    private static OmniProbeResult Read(HttpResponseMessage response, string body, bool telegram)
    {
        var root = Parse(body);
        if (response.IsSuccessStatusCode && (!telegram || IsTrue(root, "ok")))
        {
            return new OmniProbeResult(Ok: true, Error: null, Username(root));
        }

        var status = ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture);
        return new OmniProbeResult(Ok: false, Error: $"HTTP {status}: {Reason(root) ?? response.ReasonPhrase}");
    }

    private static JsonElement Parse(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            // A body that is not JSON carries no detail.
            return default;
        }
    }

    private static JsonElement? Member(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var value) ? value : null;

    private static bool IsTrue(JsonElement element, string property) => Member(element, property) is { ValueKind: JsonValueKind.True };

    private static string? Username(JsonElement root) => Member(root, "result") is { } result ? Text(result, "username") : null;

    private static string? Reason(JsonElement root)
    {
        var nested = Member(root, "error") is { } error ? Text(error, "message") : null;
        return nested ?? Text(root, "description") ?? Text(root, "message");
    }

    private static string? Text(JsonElement element, string property) =>
        Member(element, property) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;

    private static OmniProbeResult Scrub(OmniProbeResult result, OmniProbeAccount account)
    {
        if (result.Error is not { } error)
        {
            return result;
        }

        foreach (var secret in account.Credentials.Values.Where(v => v.Length > 3))
        {
            error = error.Replace(secret, "***", StringComparison.Ordinal);
        }

        return result with { Error = error.Length > MaxErrorLength ? error[..MaxErrorLength] : error };
    }

    private Uri Telegram(string token, string method) => new(options.Value.TelegramBaseUrl, "./bot" + token + "/" + method);

    private Task<OmniProbeResult> TestTelegramAsync(OmniProbeAccount account, CancellationToken cancellationToken) =>
        Value(account, OmniCredentialKeys.BotToken) is { } token
            ? SendAsync(() => new HttpRequestMessage(HttpMethod.Get, Telegram(token, "getMe")), account, telegram: true, cancellationToken)
            : Task.FromResult(Missing);

    private Task<OmniProbeResult> TestWhatsAppAsync(OmniProbeAccount account, CancellationToken cancellationToken)
    {
        if (Value(account, OmniCredentialKeys.AccessToken) is not { } token || account.WabaPhoneNumberId is not { Length: > 0 } phone)
        {
            return Task.FromResult(Missing);
        }

        var url = new Uri(options.Value.WhatsAppBaseUrl, Uri.EscapeDataString(phone) + "?fields=id,display_phone_number,verified_name");
        return SendAsync(
            () => new HttpRequestMessage(HttpMethod.Get, url) { Headers = { Authorization = new AuthenticationHeaderValue("Bearer", token) } },
            account,
            telegram: false,
            cancellationToken);
    }

    private Task<OmniProbeResult> TestTwilioAsync(OmniProbeAccount account, CancellationToken cancellationToken)
    {
        if (Value(account, OmniCredentialKeys.AccountSid) is not { } sid || Value(account, OmniCredentialKeys.AuthToken) is not { } token)
        {
            return Task.FromResult(Missing);
        }

        var url = new Uri(options.Value.TwilioBaseUrl, "2010-04-01/Accounts/" + Uri.EscapeDataString(sid) + ".json");
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(sid + ":" + token));
        return SendAsync(
            () => new HttpRequestMessage(HttpMethod.Get, url) { Headers = { Authorization = new AuthenticationHeaderValue("Basic", basic) } },
            account,
            telegram: false,
            cancellationToken);
    }

    private Task<OmniProbeResult> TestSkebbyAsync(OmniProbeAccount account, CancellationToken cancellationToken) =>
        Value(account, OmniCredentialKeys.UserKey) is { } userKey && Value(account, OmniCredentialKeys.AccessToken) is { } token
            ? SendAsync(() => Skebby(userKey, token), account, telegram: false, cancellationToken)
            : Task.FromResult(Missing);

    private HttpRequestMessage Skebby(string userKey, string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, new Uri(options.Value.SkebbyBaseUrl, "status"));
        _ = request.Headers.TryAddWithoutValidation("user_key", userKey);
        _ = request.Headers.TryAddWithoutValidation("Access_token", token);
        return request;
    }

    private async Task<OmniProbeResult> SendAsync(Func<HttpRequestMessage> create, OmniProbeAccount account, bool telegram, CancellationToken cancellationToken)
    {
        try
        {
            using var request = create();
            using var client = clients.CreateClient(ClientName);
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return Scrub(Read(response, body, telegram), account);
        }
        catch (HttpRequestException)
        {
            return new OmniProbeResult(Ok: false, Error: "provider_unreachable");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new OmniProbeResult(Ok: false, Error: "provider_timeout");
        }
    }
}
