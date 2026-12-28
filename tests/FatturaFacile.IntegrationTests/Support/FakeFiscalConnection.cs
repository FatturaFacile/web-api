// <copyright file="FakeFiscalConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A printer that answers, stays silent after receiving, or cannot be reached, according to its host name.</summary>
public sealed class FakeFiscalConnection : IFiscalDeviceConnection
{
    private int _receipts;

    /// <summary>Gets how many documents were handed to a printer.</summary>
    public int Receipts => Volatile.Read(ref _receipts);

    /// <inheritdoc/>
    public Task<string> ExchangeAsync(FiscalDeviceEndpoint endpoint, string operation, string payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (string.Equals(endpoint.Host, "off.lan", StringComparison.Ordinal))
        {
            throw new FiscalDeviceUnreachableException("No route.");
        }

        _ = Interlocked.Increment(ref _receipts);
        return string.Equals(endpoint.Host, "slow.lan", StringComparison.Ordinal)
            ? throw new FiscalDeviceUnreachableException("Timed out.") { MayHaveReached = true }
            : Task.FromResult("<CustomResponse success=\"true\"><addInfo><fiscalReceiptNumber>7</fiscalReceiptNumber><zRepNumber>1</zRepNumber></addInfo></CustomResponse>");
    }

    /// <inheritdoc/>
    public Task<string> RequestAsync(FiscalCloudRequest request, int timeoutMs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var path = request.Url.AbsolutePath;
        const string Paid = /*lang=json,strict*/ "{\"status\":\"succeeded\",\"latest_charge\":{\"payment_method_details\":{\"card_present\":{\"last4\":\"4242\",\"brand\":\"visa\",\"authorization_code\":\"A1\"}}}}";
        return Task.FromResult(path.EndsWith("/payment_intents", StringComparison.Ordinal) ? /*lang=json,strict*/ "{\"id\":\"pi_1\"}" : Paid);
    }

    /// <inheritdoc/>
    public Task ProbeAsync(FiscalDeviceEndpoint endpoint, CancellationToken cancellationToken) => Task.CompletedTask;
}
