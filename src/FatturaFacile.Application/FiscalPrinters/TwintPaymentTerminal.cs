// <copyright file="TwintPaymentTerminal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// TWINT by QR code: a payload with the exact amount, signed with the webhook secret of the device. The confirmation reaches the callback of the
/// transaction; until it arrives a status check leaves the payment waiting.
/// </summary>
/// <param name="gateway">Reads the driver credentials.</param>
/// <param name="options">The settings.</param>
public sealed class TwintPaymentTerminal(FiscalDeviceGateway gateway, IOptions<FiscalPrinterOptions> options) : IPaymentTerminal
{
    /// <summary>The provider.</summary>
    public const string Provider = "TwintQr";

    /// <inheritdoc/>
    public bool Supports(string provider) => string.Equals(provider, Provider, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<TerminalOutcome> InitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(device);
        var reference = "TW-" + transaction.Id.ToString("N")[^12..].ToUpperInvariant();
        var merchant = TerminalSetup.Of(device).MerchantId;
        var signed = gateway.Settings(device).TryGetValue("webhook_secret", out var secret);

        // A real payment needs the merchant to be paid and the secret its confirmation is signed with.
        var real = string.Equals(options.Value.TerminalTransport ?? options.Value.Transport, FiscalDeviceGateway.Network, StringComparison.OrdinalIgnoreCase);
        if (real && (string.IsNullOrEmpty(merchant) || !signed))
        {
            throw TerminalSetup.NotConfigured();
        }

        var query = string.Create(
            CultureInfo.InvariantCulture,
            $"merchant={Uri.EscapeDataString(string.IsNullOrEmpty(merchant) ? "SIMULATED" : merchant)}&amount={transaction.Amount:0.00}&currency={transaction.Currency}&ref={reference}");
        var payload = "twint://pay?" + query;
        if (signed)
        {
            payload += "&sig=" + Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret!), Encoding.UTF8.GetBytes(query)));
        }

        return Task.FromResult(new TerminalOutcome(TerminalTransactionStatuses.AwaitingCustomer) { TerminalReferenceId = reference, QrPayload = payload, RawRequest = payload });
    }

    /// <inheritdoc/>
    public Task<TerminalOutcome> PollAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken) =>
        Task.FromResult(new TerminalOutcome(TerminalTransactionStatuses.AwaitingCustomer));

    /// <inheritdoc/>
    public Task<TerminalOutcome> CancelAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken) =>
        Task.FromResult(new TerminalOutcome(TerminalTransactionStatuses.Cancelled));
}
