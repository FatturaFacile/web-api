// <copyright file="HttpPagoPaGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPa.Gateways;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.PagoPa;

/// <summary>
/// The client of the GPD services of the intermediary and of the App IO, over REST. The key goes in the subscription header of the
/// API gateway. Transport failures, HTTP 429 and 5xx are reported as failures of the services.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The settings.</param>
/// <param name="timeProvider">The clock, the system clock when not given.</param>
public sealed class HttpPagoPaGateway(HttpClient client, IOptions<PagoPaOptions> options, TimeProvider? timeProvider = null) : IPagoPaGateway
{
    private const string KeyHeader = "Ocp-Apim-Subscription-Key";
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";
    private const string FiscalCodeKey = "fiscal_code";

    private readonly TimeProvider clock = timeProvider ?? TimeProvider.System;

    /// <inheritdoc/>
    public Task<PagoPaConnectionResult> TestConnectionAsync(PagoPaGatewayTarget target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        return TestConnectionCoreAsync(target, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PagoPaPublishReceipt> PublishAsync(PagoPaGatewayTarget target, PagoPaPublishRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(request);
        return PublishCoreAsync(target, request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task CancelAsync(PagoPaGatewayTarget target, string creditorFiscalCode, string iupd, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(creditorFiscalCode);
        ArgumentNullException.ThrowIfNull(iupd);
        return CancelCoreAsync(target, creditorFiscalCode, iupd, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PagoPaAppIoReceipt> NotifyAppIoAsync(PagoPaGatewayTarget target, PagoPaAppIoMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(message);
        return NotifyCoreAsync(target, message, cancellationToken);
    }

    private static int Elapsed(long started) => (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds;

    private static JsonObject ParseObject(string body)
    {
        try
        {
            return JsonNode.Parse(body) as JsonObject ?? [];
        }
        catch (System.Text.Json.JsonException)
        {
            return [];
        }
    }

    private static string? Pick(JsonObject data, params string[] names) =>
        names.Select(n => data[n]?.ToString()).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));

    private static PagoPaGatewayException Failure(HttpStatusCode status, string body)
    {
        var data = ParseObject(body);
        var detail = Pick(data, "detail", "message");
        var number = ((int)status).ToString(CultureInfo.InvariantCulture);
        return new PagoPaGatewayException(
            "The services answered HTTP " + number + (detail is null ? "." : ": " + detail),
            (int)status,
            Pick(data, "code", "title"));
    }

    private static Uri Address(string location) =>
        Uri.TryCreate(location, UriKind.Absolute, out var url) && string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            ? url
            : throw PagoPaErrors.NotConfigured();

    private static string Base(string? location) =>
        string.IsNullOrWhiteSpace(location) ? throw PagoPaErrors.NotConfigured() : location.TrimEnd('/');

    private static JsonObject Transfer(PagoPaTransferLine line, int index, PagoPaPublishRequest request) => new()
    {
        ["idTransfer"] = (index + 1).ToString(CultureInfo.InvariantCulture),
        ["amount"] = line.AmountCents,
        ["remittanceInformation"] = line.Label ?? request.Causale ?? request.DebtorName,
        ["category"] = line.Kind,
        ["iban"] = line.Iban.Replace(" ", string.Empty, StringComparison.Ordinal),
    };

    private static string EndOfDay(DateOnly date) => date.ToDateTime(TimeOnly.MaxValue).ToString(DateFormat, CultureInfo.InvariantCulture);

    private static JsonObject Option(PagoPaPublishPayment entry, PagoPaPublishRequest request) => new()
    {
        ["iuv"] = entry.Iuv,
        ["nav"] = entry.NoticeNumber,
        ["amount"] = entry.AmountCents,
        ["description"] = request.Causale ?? request.DebtorName,
        ["isPartialPayment"] = request.Payments.Count > 1,
        ["dueDate"] = EndOfDay(entry.DueDate),
        ["retentionDate"] = EndOfDay(request.ValidityDate ?? entry.DueDate),
        ["transfer"] = new JsonArray([.. entry.Transfers.Select((line, index) => (JsonNode?)Transfer(line, index, request))]),
    };

    private static JsonObject Position(PagoPaPublishRequest request) => new()
    {
        ["iupd"] = request.Iupd,
        ["type"] = "F",
        ["fiscalCode"] = request.DebtorFiscalCode,
        ["fullName"] = request.DebtorName,
        ["companyName"] = request.CreditorName,
        ["switchToExpired"] = false,
        ["paymentOption"] = new JsonArray([.. request.Payments.Select(entry => (JsonNode?)Option(entry, request))]),
    };

    private static HttpRequestMessage Request(HttpMethod method, Uri address, string key, JsonObject? body)
    {
        var request = new HttpRequestMessage(method, address);
        _ = request.Headers.TryAddWithoutValidation(KeyHeader, key);
        request.Headers.Accept.ParseAdd("application/json");
        if (body is not null)
        {
            request.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        }

        return request;
    }

    private async Task<PagoPaConnectionResult> TestConnectionCoreAsync(PagoPaGatewayTarget target, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        try
        {
            using var request = Request(HttpMethod.Get, Address(Base(target.GpdBaseUrl) + "/info"), target.ApiKey, body: null);
            var (status, body) = await SendAsync(request, cancellationToken).ConfigureAwait(false);
            var data = ParseObject(body);
            var authenticated = (int)status is >= 200 and <= 299;
            return new PagoPaConnectionResult(
                Reachable: true,
                authenticated,
                Elapsed(started),
                authenticated ? Pick(data, "description", "message") ?? "OK" : Failure(status, body).Message,
                Pick(data, "environment"));
        }
        catch (PagoPaGatewayException exception)
        {
            return new PagoPaConnectionResult(Reachable: false, Authenticated: false, Elapsed(started), exception.Message);
        }
    }

    private async Task<PagoPaPublishReceipt> PublishCoreAsync(PagoPaGatewayTarget target, PagoPaPublishRequest request, CancellationToken cancellationToken)
    {
        var path = "/organizations/" + Uri.EscapeDataString(request.CreditorFiscalCode) + "/debtpositions?toPublish=true";
        using var message = Request(HttpMethod.Post, Address(Base(target.GpdBaseUrl) + path), target.ApiKey, Position(request));
        var (status, body) = await SendAsync(message, cancellationToken).ConfigureAwait(false);
        var data = (int)status is >= 200 and <= 299 ? ParseObject(body) : throw Failure(status, body);
        return new PagoPaPublishReceipt(Pick(data, "iupd") ?? request.Iupd, clock.GetUtcNow().UtcDateTime);
    }

    private async Task CancelCoreAsync(PagoPaGatewayTarget target, string creditorFiscalCode, string iupd, CancellationToken cancellationToken)
    {
        var path = "/organizations/" + Uri.EscapeDataString(creditorFiscalCode) + "/debtpositions/" + Uri.EscapeDataString(iupd);
        using var message = Request(HttpMethod.Delete, Address(Base(target.GpdBaseUrl) + path), target.ApiKey, body: null);
        var (status, body) = await SendAsync(message, cancellationToken).ConfigureAwait(false);

        // A position that GPD no longer holds is as good as withdrawn.
        if ((int)status is not (>= 200 and <= 299) && status != HttpStatusCode.NotFound)
        {
            throw Failure(status, body);
        }
    }

    private async Task<PagoPaAppIoReceipt> NotifyCoreAsync(PagoPaGatewayTarget target, PagoPaAppIoMessage message, CancellationToken cancellationToken)
    {
        var content = new JsonObject
        {
            ["subject"] = message.Subject,
            ["markdown"] = message.Markdown,
            ["due_date"] = EndOfDay(message.DueDate) + "Z",
            ["payment_data"] = new JsonObject
            {
                ["amount"] = message.AmountCents,
                ["notice_number"] = message.NoticeNumber,
                ["invalid_after_due_date"] = false,
            },
        };
        var body = new JsonObject { [FiscalCodeKey] = message.FiscalCode, ["content"] = content };
        using var request = Request(HttpMethod.Post, Address(options.Value.AppIoBaseUrl.TrimEnd('/') + "/messages"), target.AppIoApiKey, body);
        var (status, answer) = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        var data = (int)status is >= 200 and <= 299 ? ParseObject(answer) : throw Failure(status, answer);
        return new PagoPaAppIoReceipt(Pick(data, "id") ?? throw new PagoPaGatewayException("The App IO answered without a message id.", 502, "invalid_response"), clock.GetUtcNow().UtcDateTime);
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
            throw new PagoPaGatewayException("The services cannot be reached.", gatewayStatus: null, "network_error", networkFailure: true);
        }
    }
}
