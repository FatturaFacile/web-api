// <copyright file="MatchBankLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Matches a statement line to an invoice by hand ("POST /api/v1/banking/statements/lines/{lineId}/manual-match" and
/// "POST /api/v1/banking/reconciliation/transactions/{lineId}/match", Laravel "ManualMatchRequest"): a credit pays a customer
/// invoice, a debit a supplier invoice.
/// </summary>
/// <param name="LineId">The line.</param>
public sealed record MatchBankLineCommand(Guid LineId) : ICommand<BankStatementLineDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer or supplier invoice (required, must exist).
    /// </summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>
    /// Gets how a difference between the line and the open amount is handled: "none" (default), "write_off" or "partial".
    /// </summary>
    public Optional<string?> DifferenceHandling { get; init; }
}
