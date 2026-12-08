// <copyright file="HttpEbillGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// The client of the SIX Paynet and PostFinance access points, over REST (OAuth client credentials, JSON answers) or
/// SOAP. Transport failures, HTTP 429 and 5xx are transient.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="cache">The cache of the access tokens.</param>
public sealed class HttpEbillGateway(HttpClient client, IMemoryCache cache) : IEbillGateway
{
    private const int DefaultTokenSeconds = 600;
    private const int MinimumTokenSeconds = 60;
    private const int TokenMarginSeconds = 30;

    /// <inheritdoc/>
    public Task<EbillConnectionResult> TestConnectionAsync(EbillGatewayTarget target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        return TestConnectionCoreAsync(target, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ParticipantRecord?> LookupParticipantAsync(EbillGatewayTarget target, ParticipantLookupCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(criteria);
        return LookupCoreAsync(target, criteria, cancellationToken);
    }

    private static int Elapsed(long started) => (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds;

    private static JsonObject ParseObject(string body)
    {
        try
        {
            return JsonNode.Parse(body) as JsonObject ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static EbillGatewayException Failure(HttpStatusCode status, string body)
    {
        var data = ParseObject(body);
        var detail = GatewayPayloadMapper.Pick(data, "message");
        var number = ((int)status).ToString(CultureInfo.InvariantCulture);
        return new EbillGatewayException(
            "The gateway answered HTTP " + number + (detail is null ? "." : ": " + detail),
            (int)status,
            GatewayPayloadMapper.Pick(data, "code", "error"));
    }

    private static Uri Address(string location) =>
        Uri.TryCreate(location, UriKind.Absolute, out var url) && string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            ? url
            : throw new EbillGatewayException("The gateway URL is not a valid https address.", gatewayStatus: null, "not_configured");

    private static string BaseAddress(EbillGatewayTarget target)
    {
        var address = (target.ApiBaseUrl ?? string.Empty).TrimEnd('/');
        return address.Length > 0
            ? address
            : throw new EbillGatewayException("The gateway URL is not configured.", gatewayStatus: null, "not_configured");
    }

    private static HttpRequestMessage SoapRequest(EbillGatewayTarget target, string address, string operation, IReadOnlyDictionary<string, string> arguments)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, Address(address + "/soap"))
        {
            Content = new StringContent(EbillSoapMessages.Envelope(target, operation, arguments), Encoding.UTF8, "text/xml"),
        };
        request.Headers.Add("SOAPAction", operation);
        return request;
    }

    private async Task<EbillConnectionResult> TestConnectionCoreAsync(EbillGatewayTarget target, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        try
        {
            var data = await CallAsync(target, "ping", "v1/ping", new Dictionary<string, string>(StringComparer.Ordinal), cancellationToken).ConfigureAwait(false);
            return new EbillConnectionResult(
                Reachable: true,
                Authenticated: true,
                Elapsed(started),
                GatewayPayloadMapper.Pick(data, "message") ?? "OK",
                GatewayPayloadMapper.Pick(data, "environment"));
        }
        catch (EbillGatewayException exception)
        {
            return new EbillConnectionResult(exception.GatewayStatus is not null, Authenticated: false, Elapsed(started), exception.Message);
        }
    }

    private async Task<ParticipantRecord?> LookupCoreAsync(EbillGatewayTarget target, ParticipantLookupCriteria criteria, CancellationToken cancellationToken)
    {
        var arguments = new Dictionary<string, string>(StringComparer.Ordinal) { [criteria.Type] = criteria.Value };
        try
        {
            var data = await CallAsync(target, "FindParticipant", "v1/participants", arguments, cancellationToken).ConfigureAwait(false);
            return GatewayPayloadMapper.Participant(data["participant"] as JsonObject ?? data);
        }
        catch (EbillGatewayException exception) when (exception.GatewayStatus == (int)HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    private async Task<JsonObject> CallAsync(EbillGatewayTarget target, string operation, string path, IReadOnlyDictionary<string, string> arguments, CancellationToken cancellationToken)
    {
        var address = BaseAddress(target);
        var soap = string.Equals(target.Protocol, EbillProtocols.SoapEbinterface, StringComparison.Ordinal);
        using var request = soap
            ? SoapRequest(target, address, operation, arguments)
            : await RestRequestAsync(target, address, path, arguments, cancellationToken).ConfigureAwait(false);
        var (status, body) = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        Func<string, JsonObject> read = soap ? EbillSoapMessages.Parse : ParseObject;
        return (int)status is >= 200 and <= 299 ? read(body) : throw Failure(status, body);
    }

    private async Task<HttpRequestMessage> RestRequestAsync(EbillGatewayTarget target, string address, string path, IReadOnlyDictionary<string, string> arguments, CancellationToken cancellationToken)
    {
        var token = await TokenAsync(target, address, cancellationToken).ConfigureAwait(false);
        var query = string.Join('&', arguments.Select(a => Uri.EscapeDataString(a.Key) + "=" + Uri.EscapeDataString(a.Value)));
        var request = new HttpRequestMessage(HttpMethod.Get, Address(address + "/" + path + (query.Length == 0 ? string.Empty : "?" + query)));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return request;
    }

    private async Task<string> TokenAsync(EbillGatewayTarget target, string address, CancellationToken cancellationToken)
    {
        // The address is part of the key: a token is never sent to another gateway than the one that issued it.
        var key = "ebill-token:" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(
            string.Join('\n', target.SettingId.ToString("N"), address, target.ClientId, target.ClientSecret))));
        if (cache.TryGetValue(key, out string? cached) && cached is not null)
        {
            return cached;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, Address(address + "/oauth/token"))
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = target.ClientId ?? string.Empty,
                ["client_secret"] = target.ClientSecret,
            }),
        };
        var (status, body) = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        var data = ParseObject(body);
        var token = ((int)status is >= 200 and <= 299 ? GatewayPayloadMapper.Pick(data, "access_token") : null)
            ?? throw new EbillGatewayException("The gateway refused the credentials.", (int)status, "invalid_credentials");
        var seconds = int.TryParse(GatewayPayloadMapper.Pick(data, "expires_in"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var expiresIn)
            ? expiresIn
            : DefaultTokenSeconds;
        _ = cache.Set(key, token, TimeSpan.FromSeconds(Math.Max(MinimumTokenSeconds, seconds - TokenMarginSeconds)));
        return token;
    }

    private async Task<(HttpStatusCode Status, string Body)> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return (response.StatusCode, body);
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            // The transport message is not repeated: it may describe the internal network.
            throw new EbillGatewayException("The gateway cannot be reached.", gatewayStatus: null, "network_error", networkFailure: true);
        }
    }
}
