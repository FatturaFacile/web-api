// <copyright file="MatchReconciliationLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Matches a bank statement line with a record of the books by hand, with an optional allocated amount.
/// </summary>
public sealed record MatchReconciliationLineCommand : ICommand<BankStatementLineDto>, ITransactionalRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatchReconciliationLineCommand"/> class.
    /// </summary>
    /// <param name="lineId">The statement line.</param>
    public MatchReconciliationLineCommand(Guid lineId)
    {
        LineId = lineId;
    }

    /// <summary>Gets the statement line.</summary>
    public Guid LineId { get; }

    /// <summary>Gets the reconciliation the match belongs to.</summary>
    public Optional<Guid?> BankReconciliationId { get; init; }

    /// <summary>Gets the kind of record matched (customer_payment, supplier_payment, journal_entry, bank_fee...).</summary>
    public Optional<string?> MatchedEntityType { get; init; }

    /// <summary>Gets the record matched.</summary>
    public Optional<Guid?> MatchedEntityId { get; init; }

    /// <summary>Gets the part of the line the record absorbs, the whole line when left out.</summary>
    public Optional<decimal?> AllocatedAmount { get; init; }
}
