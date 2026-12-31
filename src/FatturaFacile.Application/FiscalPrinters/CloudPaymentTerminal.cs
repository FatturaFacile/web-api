// <copyright file="CloudPaymentTerminal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// The cloud card readers: Stripe Terminal and SumUp. The secret key is the encrypted driver setting "terminal_api_key" of the device; the reader
/// and merchant identifiers are in the terminal configuration.
/// </summary>
/// <param name="connection">The network connection.</param>
/// <param name="gateway">Reads the driver credentials.</param>
/// <param name="options">The settings.</param>
public sealed class CloudPaymentTerminal(IFiscalDeviceConnection connection, FiscalDeviceGateway gateway, IOptions<FiscalPrinterOptions> options) : IPaymentTerminal
{
    private const string Stripe = "StripeTerminal";
    private const string SumUp = "SumUp";

    /// <inheritdoc/>
    public bool Supports(string provider) => string.Equals(provider, Stripe, StringComparison.Ordinal) || string.Equals(provider, SumUp, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<TerminalOutcome> InitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(device);
        return string.Equals(transaction.Provider, Stripe, StringComparison.Ordinal)
            ? StripeInitiateAsync(transaction, device, cancellationToken)
            : SumUpInitiateAsync(transaction, device, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TerminalOutcome> PollAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(device);
        return string.Equals(transaction.Provider, Stripe, StringComparison.Ordinal)
            ? StripePollAsync(transaction, device, cancellationToken)
            : SumUpPollAsync(transaction, device, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TerminalOutcome> CancelAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(device);
        return CancelCoreAsync(transaction, device, cancellationToken);
    }

    private static string Base(string url) => url.TrimEnd('/');

    private static string Segment(string? value) => Uri.EscapeDataString(TerminalSetup.Required(value));

    private static long MinorUnits(PaymentTerminalTransaction transaction) => (long)Math.Round(transaction.Amount * 100m, 0, MidpointRounding.AwayFromZero);

    private static string? Text(JsonNode? node) => node is JsonValue value && value.TryGetValue<string>(out var text) && text.Length > 0 ? text : null;

    private static string? Masked(JsonNode? lastFour) => Text(lastFour) is { } digits ? "************" + digits : null;

    private static string? Cut(string? value, int length) => value is null || value.Length <= length ? value : value[..length];

    private string Key(FiscalPrinterDevice device) =>
        gateway.Settings(device).TryGetValue("terminal_api_key", out var key) ? key : throw TerminalSetup.NotConfigured();

    private async Task<JsonNode> CallAsync(FiscalPrinterDevice device, FiscalCloudRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var raw = await connection.RequestAsync(request, device.TimeoutMs, cancellationToken).ConfigureAwait(false);
            return JsonNode.Parse(raw) as JsonObject ?? [];
        }
        catch (FiscalDeviceUnreachableException exception)
        {
            throw TerminalSetup.Unreachable(exception.Message);
        }
        catch (JsonException exception)
        {
            throw TerminalSetup.Unreachable(exception.Message);
        }
    }

    private async Task<TerminalOutcome> StripeInitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var reader = Segment(TerminalSetup.Of(device).ReaderId);
        var key = Key(device);
        var root = Base(options.Value.StripeUrl);
        var form = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["amount"] = MinorUnits(transaction).ToString(CultureInfo.InvariantCulture),
            ["currency"] = transaction.Currency.ToLowerInvariant(),
            ["payment_method_types[]"] = "card_present",
            ["capture_method"] = "automatic",
            ["metadata[transaction_id]"] = transaction.Id.ToString("D", CultureInfo.InvariantCulture),
        };
        var intent = await CallAsync(device, new FiscalCloudRequest(new Uri(root + "/v1/payment_intents"), key, form), cancellationToken).ConfigureAwait(false);
        var intentId = Text(intent["id"]) ?? throw TerminalSetup.Unreachable("No payment intent.");
        var process = await CallAsync(
            device,
            new FiscalCloudRequest(new Uri($"{root}/v1/terminal/readers/{reader}/process_payment_intent"), key, new Dictionary<string, string>(StringComparer.Ordinal) { ["payment_intent"] = intentId }),
            cancellationToken).ConfigureAwait(false);
        return new TerminalOutcome(TerminalTransactionStatuses.AwaitingCustomer)
        {
            TerminalReferenceId = Cut(intentId, 100),
            RawRequest = FiscalJson.Write(new { PaymentIntent = intentId }),
            RawResponse = process.ToJsonString(),
        };
    }

    private async Task<TerminalOutcome> StripePollAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var url = new Uri($"{Base(options.Value.StripeUrl)}/v1/payment_intents/{Segment(transaction.TerminalReferenceId)}?expand[]=latest_charge");
        var intent = await CallAsync(device, new FiscalCloudRequest(url, Key(device)), cancellationToken).ConfigureAwait(false);
        var card = ((intent["latest_charge"] as JsonObject)?["payment_method_details"] as JsonObject)?["card_present"] as JsonObject;
        var status = Text(intent["status"]) switch
        {
            "succeeded" => TerminalTransactionStatuses.Approved,
            "canceled" => TerminalTransactionStatuses.Cancelled,
            "requires_payment_method" when intent["last_payment_error"] is not null => TerminalTransactionStatuses.Declined,
            _ => TerminalTransactionStatuses.AwaitingCustomer,
        };
        return new TerminalOutcome(status)
        {
            AuthorizationCode = Cut(Text(card?["authorization_code"]), 40),
            MaskedPan = Masked(card?["last4"]),
            CardBrand = Cut(Text(card?["brand"]), 30),
            RawResponse = intent.ToJsonString(),
        };
    }

    private async Task<TerminalOutcome> SumUpInitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var config = TerminalSetup.Of(device);
        var url = new Uri($"{Base(options.Value.SumUpUrl)}/v0.1/merchants/{Segment(config.MerchantId)}/readers/{Segment(config.ReaderId)}/checkout");
        var body = FiscalJson.Write(new
        {
            TotalAmount = new { Value = MinorUnits(transaction), Currency = transaction.Currency.ToUpperInvariant(), MinorUnit = 2 },
            Description = transaction.Id.ToString("D", CultureInfo.InvariantCulture),
        });
        var answer = await CallAsync(device, new FiscalCloudRequest(url, Key(device), Json: body), cancellationToken).ConfigureAwait(false);
        return new TerminalOutcome(TerminalTransactionStatuses.AwaitingCustomer)
        {
            TerminalReferenceId = Cut(Text((answer["data"] as JsonObject)?["client_transaction_id"]), 100),
            RawRequest = body,
            RawResponse = answer.ToJsonString(),
        };
    }

    private async Task<TerminalOutcome> SumUpPollAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var merchant = Segment(TerminalSetup.Of(device).MerchantId);
        var url = new Uri($"{Base(options.Value.SumUpUrl)}/v2.1/merchants/{merchant}/transactions?client_transaction_id={Segment(transaction.TerminalReferenceId)}");
        var answer = await CallAsync(device, new FiscalCloudRequest(url, Key(device)), cancellationToken).ConfigureAwait(false);
        var card = answer["card"] as JsonObject;
        var status = Text(answer["status"])?.ToUpperInvariant() switch
        {
            "SUCCESSFUL" => TerminalTransactionStatuses.Approved,
            "FAILED" => TerminalTransactionStatuses.Declined,
            "CANCELLED" => TerminalTransactionStatuses.Cancelled,
            _ => TerminalTransactionStatuses.AwaitingCustomer,
        };
        return new TerminalOutcome(status)
        {
            AuthorizationCode = Cut(Text(answer["auth_code"]), 40),
            MaskedPan = Masked(card?["last_4_digits"]),
            CardBrand = Cut(Text(card?["type"]), 30),
            RawResponse = answer.ToJsonString(),
        };
    }

    private async Task<TerminalOutcome> CancelCoreAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        if (string.Equals(transaction.Provider, Stripe, StringComparison.Ordinal))
        {
            var url = new Uri($"{Base(options.Value.StripeUrl)}/v1/terminal/readers/{Segment(TerminalSetup.Of(device).ReaderId)}/cancel_action");
            _ = await CallAsync(device, new FiscalCloudRequest(url, Key(device), IsPost: true), cancellationToken).ConfigureAwait(false);
        }

        return new TerminalOutcome(TerminalTransactionStatuses.Cancelled);
    }
}
