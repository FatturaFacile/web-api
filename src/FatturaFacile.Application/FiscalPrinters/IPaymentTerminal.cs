// <copyright file="IPaymentTerminal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Drives one family of payment terminals.</summary>
public interface IPaymentTerminal
{
    /// <summary>Whether the family serves a provider.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public bool Supports(string provider);

    /// <summary>Sends the exact amount to the terminal.</summary>
    /// <param name="transaction">The payment.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<TerminalOutcome> InitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken);

    /// <summary>Asks where the payment stands.</summary>
    /// <param name="transaction">The payment.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<TerminalOutcome> PollAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken);

    /// <summary>Cancels the payment on the terminal.</summary>
    /// <param name="transaction">The payment.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<TerminalOutcome> CancelAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken);
}
