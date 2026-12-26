// <copyright file="StripePaymentLinkGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Integrations.Payments;

namespace FatturaFacile.Infrastructure.Integrations;

/// <summary>
/// Stripe Checkout Sessions (Laravel "StripePaymentLinkGateway"). The only address called is the fixed Stripe API; no request,
/// response or credential is logged.
/// </summary>
/// <param name="clients">The HTTP clients.</param>
/// <param name="time">The clock.</param>
public sealed class StripePaymentLinkGateway(IHttpClientFactory clients, TimeProvider time) : IPaymentLinkGateway
{
    /// <summary>The name of the HTTP client.</summary>
    public const string ClientName = "stripe";

    private const int SignatureToleranceSeconds = 300;

    private static readonly Uri SessionsUrl = new("https://api.stripe.com/v1/checkout/sessions");

    private static readonly Dictionary<string, (string Type, string[] Currencies)> Methods = new(StringComparer.Ordinal)
    {
        [PaymentLinkMethods.Card] = ("card", ["EUR", "CHF"]),
        [PaymentLinkMethods.Twint] = ("twint", ["CHF"]),
        [PaymentLinkMethods.Sepa] = ("sepa_debit", ["EUR"]),
        [PaymentLinkMethods.Paypal] = ("paypal", ["EUR"]),
    };

    /// <inheritdoc/>
    public string Name => PaymentProviders.Stripe;

    /// <inheritdoc/>
    public IReadOnlyList<string> SupportedMethods { get; } = [.. Methods.Keys];

    /// <inheritdoc/>
    public Task<PaymentGatewayPage> CreatePageAsync(PaymentGatewayRequest request, PaymentGatewayCredentials credentials, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(credentials);
        return CreatePageCoreAsync(request, credentials, cancellationToken);
    }

    /// <inheritdoc/>
    public PaymentConfirmation? ReadWebhook(string body, string? signature, PaymentGatewayCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(credentials);
        AssertSigned(body, signature ?? string.Empty, credentials.WebhookSecret);
        try
        {
            using var document = JsonDocument.Parse(body);
            return Confirmation(document.RootElement);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static PaymentConfirmation? Confirmation(JsonElement root)
    {
        var type = PaymentJson.Text(root, "type");
        var paidType = string.Equals(type, "checkout.session.completed", StringComparison.Ordinal)
            || string.Equals(type, "checkout.session.async_payment_succeeded", StringComparison.Ordinal);
        return paidType && PaymentJson.Text(root, "id") is { } eventId && Session(root) is { } session ? SessionConfirmation(eventId, session) : null;
    }

    private static JsonElement? Session(JsonElement root) =>
        root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object && data.TryGetProperty("object", out var session)
            ? session
            : null;

    private static PaymentConfirmation? SessionConfirmation(string eventId, JsonElement session)
    {
        if (!string.Equals(PaymentJson.Text(session, "payment_status"), "paid", StringComparison.Ordinal)
            || PaymentJson.Text(session, "id") is not { } reference
            || PaymentJson.Amount(session, "amount_total") is not { } cents)
        {
            return null;
        }

        var currency = (PaymentJson.Text(session, "currency") ?? string.Empty).ToUpperInvariant();
        return new PaymentConfirmation(eventId, reference, cents / 100m, currency, Paid: true);
    }

    private static string Refusal(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var code = document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("error", out var error)
                ? PaymentJson.Text(error, "code")
                : null;
            return code is null ? "Stripe refused the payment link." : "Stripe refused the payment link (" + code + ").";
        }
        catch (JsonException)
        {
            return "Stripe refused the payment link.";
        }
    }

    private static Dictionary<string, string> Form(PaymentGatewayRequest request)
    {
        var form = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["mode"] = "payment",
            ["client_reference_id"] = request.Reference.ToString("D"),
            ["success_url"] = request.PublicBaseUrl.TrimEnd('/') + "/payment-link/completed",
            ["line_items[0][quantity]"] = "1",
            ["line_items[0][price_data][currency]"] = request.Currency.ToLowerInvariant(),
            ["line_items[0][price_data][unit_amount]"] = decimal.ToInt64(Math.Round(request.Amount * 100m, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture),
            ["line_items[0][price_data][product_data][name]"] = request.Description,
        };
        if (request.PaymentMethod is { } method)
        {
            if (!Methods.TryGetValue(method, out var mapping) || !mapping.Currencies.Contains(request.Currency, StringComparer.Ordinal))
            {
                throw new PaymentGatewayException($"Stripe cannot take {method} in {request.Currency}.");
            }

            form["payment_method_types[0]"] = mapping.Type;
        }

        return form;
    }

    private void AssertSigned(string body, string header, string? secret)
    {
        long? timestamp = null;
        var signatures = new List<string>();
        foreach (var part in header.Split(',', StringSplitOptions.TrimEntries))
        {
            var pair = part.Split('=', 2);
            if (pair is ["t", var value] && long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
            {
                timestamp = seconds;
            }
            else if (pair is ["v1", var candidate])
            {
                signatures.Add(candidate);
            }
        }

        if (string.IsNullOrEmpty(secret) || timestamp is not { } signedAt || signatures.Count == 0
            || Math.Abs(time.GetUtcNow().ToUnixTimeSeconds() - signedAt) > SignatureToleranceSeconds)
        {
            throw new PaymentGatewayException("Invalid webhook signature.");
        }

        var signed = string.Create(CultureInfo.InvariantCulture, $"{signedAt}.{body}");
        var expected = Encoding.UTF8.GetBytes(Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(signed))));
        if (!signatures.Exists(s => CryptographicOperations.FixedTimeEquals(expected, Encoding.UTF8.GetBytes(s))))
        {
            throw new PaymentGatewayException("Invalid webhook signature.");
        }
    }

    private async Task<PaymentGatewayPage> CreatePageCoreAsync(PaymentGatewayRequest request, PaymentGatewayCredentials credentials, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(credentials.SecretKey))
        {
            throw new PaymentGatewayException("The Stripe secret key is not configured.");
        }

        using var message = new HttpRequestMessage(HttpMethod.Post, SessionsUrl);
        message.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials.SecretKey + ":")));
        message.Headers.Add("Idempotency-Key", request.Reference.ToString("D"));
        message.Content = new FormUrlEncodedContent(Form(request));
        try
        {
            using var client = clients.CreateClient(ClientName);
            using var response = await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new PaymentGatewayException(Refusal(body));
            }

            using var document = JsonDocument.Parse(body);
            return PaymentJson.Text(document.RootElement, "id") is { } id && PaymentJson.Text(document.RootElement, "url") is { } url
                ? new PaymentGatewayPage(id, url)
                : throw new PaymentGatewayException("Stripe refused the payment link.");
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException or JsonException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new PaymentGatewayException("Stripe cannot be reached.", exception);
        }
    }
}
