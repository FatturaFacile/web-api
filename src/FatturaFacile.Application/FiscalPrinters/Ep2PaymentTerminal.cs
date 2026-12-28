// <copyright file="Ep2PaymentTerminal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Terminals of the Swiss ep2 family and Nexi, driven over the network with OPI style "CardServiceRequest" messages: the request carries the exact
/// amount, so the cashier never types it.
/// </summary>
/// <param name="connection">The network connection.</param>
/// <param name="clock">The clock.</param>
public sealed class Ep2PaymentTerminal(IFiscalDeviceConnection connection, IDateTimeProvider clock) : IPaymentTerminal
{
    /// <summary>The protocol of the endpoint.</summary>
    public const string Protocol = "Ep2Terminal";

    private const int DefaultPort = 20007;
    private const int MaxRaw = 4000;

    // An XML namespace identifier of the standard, never connected to.
#pragma warning disable S5332
    private const string MessageNamespace = "http://www.nrf-arts.org/IXRetail/namespace";
#pragma warning restore S5332
    private static readonly string[] Providers = ["WorldlineEp2", "SixEp2", "PostFinance", "Nexi"];

    /// <inheritdoc/>
    public bool Supports(string provider) => Providers.Contains(provider, StringComparer.Ordinal);

    /// <inheritdoc/>
    public Task<TerminalOutcome> InitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        var amount = new XElement("TotalAmount", new XAttribute("Currency", transaction.Currency), transaction.Amount.ToString("0.00", CultureInfo.InvariantCulture));
        var reference = "EP2-" + transaction.Id.ToString("N")[^12..].ToUpperInvariant();
        return ExchangeAsync("CardPayment", transaction, device, reference, amount, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TerminalOutcome> PollAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return ExchangeAsync("GetStatus", transaction, device, transaction.TerminalReferenceId, amount: null, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TerminalOutcome> CancelAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return CancelCoreAsync(transaction, device, cancellationToken);
    }

    private static TerminalOutcome Read(string raw, string request, string? reference)
    {
        var kept = raw.Length <= MaxRaw ? raw : raw[..MaxRaw];
        XElement? root;
        try
        {
            // DTD processing is prohibited by default, so no external entity is resolved.
            root = XDocument.Parse(raw.Trim()).Root;
        }
        catch (XmlException)
        {
            root = null;
        }

        string? Value(string name) => root?.Descendants().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal))?.Value is { Length: > 0 } text ? text : null;

        var status = root?.Attribute("OverallResult")?.Value.ToUpperInvariant() switch
        {
            "SUCCESS" => TerminalTransactionStatuses.Approved,
            "PENDING" => TerminalTransactionStatuses.AwaitingCustomer,
            "ABORTED" => TerminalTransactionStatuses.Cancelled,
            "TIMEOUT" => TerminalTransactionStatuses.Timeout,
            "FAILURE" => TerminalTransactionStatuses.Declined,
            _ => TerminalTransactionStatuses.Error,
        };
        return new TerminalOutcome(status)
        {
            TerminalReferenceId = reference,
            AuthorizationCode = Value("ApprovalCode"),
            MaskedPan = CardNumberMask.Of(Value("PAN")),
            CardBrand = Value("CardType"),
            RawRequest = request,
            RawResponse = kept,
        };
    }

    private Task<TerminalOutcome> ExchangeAsync(string type, PaymentTerminalTransaction transaction, FiscalPrinterDevice device, string? reference, XElement? amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        return ExchangeCoreAsync(type, transaction, device, reference, amount, cancellationToken);
    }

    private async Task<TerminalOutcome> CancelCoreAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var answer = await ExchangeAsync("AbortRequest", transaction, device, transaction.TerminalReferenceId, amount: null, cancellationToken).ConfigureAwait(false);
        return answer with { Status = TerminalTransactionStatuses.Cancelled };
    }

    private async Task<TerminalOutcome> ExchangeCoreAsync(string type, PaymentTerminalTransaction transaction, FiscalPrinterDevice device, string? reference, XElement? amount, CancellationToken cancellationToken)
    {
        var config = TerminalSetup.Of(device);
        var id = transaction.Id.ToString("D", CultureInfo.InvariantCulture);
        XNamespace space = MessageNamespace;
        amount?.Name = space + amount.Name.LocalName;

        var request = new XElement(
            space + "CardServiceRequest",
            new XAttribute("RequestType", type),
            new XAttribute("WorkstationID", config.TerminalId ?? string.Empty),
            new XAttribute("RequestID", id),
            new XElement(
                space + "POSdata",
                new XElement(space + "POSTimeStamp", clock.UtcNow.ToString("O", CultureInfo.InvariantCulture)),
                new XElement(space + "TransactionNumber", id)),
            amount).ToString(SaveOptions.DisableFormatting);
        var endpoint = new FiscalDeviceEndpoint(Protocol, TerminalSetup.Required(config.Host), config.Port ?? DefaultPort, device.TimeoutMs, new Dictionary<string, string>(StringComparer.Ordinal));
        try
        {
            var raw = await connection.ExchangeAsync(endpoint, "terminal", "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + request, cancellationToken).ConfigureAwait(false);
            return Read(raw, request, reference);
        }
        catch (FiscalDeviceUnreachableException exception)
        {
            throw TerminalSetup.Unreachable(exception.Message);
        }
    }
}
