// <copyright file="LocalPaymentLinkGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>
/// Stand-in without a provider (Laravel "LocalPaymentLinkGateway"): the page points nowhere real and a payment arrives as a
/// webhook whose raw JSON body is signed with HMAC-SHA256 in <see cref="SignatureHeader"/>. It never moves money.
/// </summary>
public sealed class LocalPaymentLinkGateway : IPaymentLinkGateway
{
    /// <summary>The signature header.</summary>
    public const string SignatureHeader = "X-Local-Signature";

    /// <inheritdoc/>
    public string Name => PaymentProviders.Local;

    /// <inheritdoc/>
    public IReadOnlyList<string> SupportedMethods => PaymentLinkMethods.All;

    /// <summary>The signature of a raw body.</summary>
    /// <param name="body">The body.</param>
    /// <param name="secret">The webhook secret.</param>
    /// <returns>The lower-case hexadecimal HMAC.</returns>
    public static string Sign(string body, string secret) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body)));

    /// <inheritdoc/>
    public Task<PaymentGatewayPage> CreatePageAsync(PaymentGatewayRequest request, PaymentGatewayCredentials credentials, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new PaymentGatewayPage($"local_{request.Reference:N}", $"/local-payment/{request.Reference:D}"));
    }

    /// <inheritdoc/>
    public PaymentConfirmation? ReadWebhook(string body, string? signature, PaymentGatewayCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(credentials);
        if (string.IsNullOrEmpty(credentials.WebhookSecret) || signature is null
            || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Sign(body, credentials.WebhookSecret)), Encoding.UTF8.GetBytes(signature)))
        {
            throw new PaymentGatewayException("The webhook is not signed correctly.");
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (PaymentJson.Text(root, "reference") is not { } reference || PaymentJson.Amount(root, "amount") is not { } amount)
            {
                return null;
            }

            var eventId = PaymentJson.Text(root, "event_id") ?? ("local_" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(body))));
            var currency = (PaymentJson.Text(root, "currency") ?? string.Empty).ToUpperInvariant();
            var paid = string.Equals(PaymentJson.Text(root, "status") ?? "paid", "paid", StringComparison.Ordinal);
            return new PaymentConfirmation(eventId, reference, amount, currency, paid);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
