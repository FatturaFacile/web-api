// <copyright file="PaymentTerminalService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// The life of a terminal payment. A final state is never overwritten; a payment the customer left unfinished is given up. With the simulated
/// transport nothing is sent: a payment is approved on the next status check, and declined when its cents are ".13".
/// </summary>
/// <param name="terminals">The terminal families.</param>
/// <param name="options">The settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PaymentTerminalService(IEnumerable<IPaymentTerminal> terminals, IOptions<FiscalPrinterOptions> options, IDateTimeProvider clock, IUnitOfWork unitOfWork)
{
    private const decimal DeclinedCents = 0.13m;

    private bool Simulated => !string.Equals(options.Value.TerminalTransport ?? options.Value.Transport, FiscalDeviceGateway.Network, StringComparison.OrdinalIgnoreCase);

    /// <summary>Hands a recorded payment to the terminal and saves the outcome.</summary>
    /// <param name="transaction">The tracked payment.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task InitiateAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return InitiateCoreAsync(transaction, device, cancellationToken);
    }

    /// <summary>Brings an open payment up to date.</summary>
    /// <param name="transaction">The tracked payment.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RefreshAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return RefreshCoreAsync(transaction, device, cancellationToken);
    }

    /// <summary>Cancels an open payment.</summary>
    /// <param name="transaction">The tracked payment.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The payment is already completed.</exception>
    public Task CancelAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return CancelCoreAsync(transaction, device, cancellationToken);
    }

    /// <summary>Records an outcome on a payment that is still open and saves it.</summary>
    /// <param name="transaction">The tracked payment.</param>
    /// <param name="outcome">The outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(PaymentTerminalTransaction transaction, TerminalOutcome outcome, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(outcome);
        return ApplyCoreAsync(transaction, outcome, cancellationToken);
    }

    private static TerminalOutcome SimulatedInitiate(PaymentTerminalTransaction transaction) =>
        new(TerminalTransactionStatuses.AwaitingCustomer)
        {
            TerminalReferenceId = "SIM-" + RandomNumberGenerator.GetHexString(12),
            RawRequest = FiscalJson.Write(new { Simulated = true, transaction.Amount, transaction.Currency }),
        };

    private static TerminalOutcome SimulatedPoll(PaymentTerminalTransaction transaction)
    {
        if (transaction.Amount % 1m == DeclinedCents)
        {
            return new TerminalOutcome(TerminalTransactionStatuses.Declined);
        }

        var twint = string.Equals(transaction.Provider, TwintPaymentTerminal.Provider, StringComparison.Ordinal);
        return new TerminalOutcome(TerminalTransactionStatuses.Approved)
        {
            AuthorizationCode = RandomNumberGenerator.GetHexString(6),
            MaskedPan = twint ? null : "************4242",
            CardBrand = transaction.Provider switch
            {
                TwintPaymentTerminal.Provider => "TWINT",
                "PostFinance" => "PostFinance Card",
                _ => "VISA",
            },
        };
    }

    private static async Task TryCancelAsync(IPaymentTerminal terminal, PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        try
        {
            _ = await terminal.CancelAsync(transaction, device, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException)
        {
            // The terminal is unreachable or done with it: the payment is marked as timed out all the same.
        }
    }

    private IPaymentTerminal For(string provider) =>
        terminals.FirstOrDefault(t => t.Supports(provider))
            ?? throw FiscalRule.Broken("provider", "terminal_provider_unsupported", "The terminal provider is not supported.", ("provider", provider));

    private async Task InitiateCoreAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var terminal = For(transaction.Provider);
        TerminalOutcome outcome;
        try
        {
            outcome = Simulated && terminal is not TwintPaymentTerminal
                ? SimulatedInitiate(transaction)
                : await terminal.InitiateAsync(transaction, device, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            await ApplyAsync(transaction, new TerminalOutcome(TerminalTransactionStatuses.Error) { RawResponse = exception.Message }, cancellationToken).ConfigureAwait(false);
            throw;
        }

        await ApplyAsync(transaction, outcome, cancellationToken).ConfigureAwait(false);
    }

    private async Task RefreshCoreAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        if (TerminalTransactionStatuses.IsFinal(transaction.Status))
        {
            return;
        }

        var terminal = For(transaction.Provider);
        var outcome = Simulated
            ? SimulatedPoll(transaction)
            : await terminal.PollAsync(transaction, device, cancellationToken).ConfigureAwait(false);
        var waited = clock.UtcNow - (transaction.CreatedAt ?? clock.UtcNow);
        if (!TerminalTransactionStatuses.IsFinal(outcome.Status) && waited.TotalSeconds > options.Value.TerminalTimeoutSeconds)
        {
            await TryCancelAsync(terminal, transaction, device, cancellationToken).ConfigureAwait(false);
            outcome = new TerminalOutcome(TerminalTransactionStatuses.Timeout) { RawResponse = outcome.RawResponse };
        }

        await ApplyAsync(transaction, outcome, cancellationToken).ConfigureAwait(false);
    }

    private async Task CancelCoreAsync(PaymentTerminalTransaction transaction, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        if (TerminalTransactionStatuses.IsFinal(transaction.Status))
        {
            throw FiscalRule.Broken(nameof(transaction), "terminal_transaction_final", "The payment is already completed.");
        }

        var terminal = For(transaction.Provider);
        var outcome = Simulated
            ? new TerminalOutcome(TerminalTransactionStatuses.Cancelled)
            : await terminal.CancelAsync(transaction, device, cancellationToken).ConfigureAwait(false);
        await ApplyAsync(transaction, outcome, cancellationToken).ConfigureAwait(false);
    }

    private async Task ApplyCoreAsync(PaymentTerminalTransaction transaction, TerminalOutcome outcome, CancellationToken cancellationToken)
    {
        if (TerminalTransactionStatuses.IsFinal(transaction.Status))
        {
            return;
        }

        transaction.Status = outcome.Status;
        transaction.TerminalReferenceId = outcome.TerminalReferenceId ?? transaction.TerminalReferenceId;
        transaction.AuthorizationCode = outcome.AuthorizationCode ?? transaction.AuthorizationCode;
        transaction.MaskedPan = outcome.MaskedPan ?? transaction.MaskedPan;
        transaction.CardBrand = outcome.CardBrand ?? transaction.CardBrand;
        transaction.QrPayload = outcome.QrPayload ?? transaction.QrPayload;
        transaction.RawRequest = outcome.RawRequest ?? transaction.RawRequest;
        transaction.RawResponse = outcome.RawResponse ?? transaction.RawResponse;
        transaction.CompletedAt = TerminalTransactionStatuses.IsFinal(outcome.Status) ? clock.UtcNow : null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
