// <copyright file="AutoReconcileStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Runs the automatic reconciliation of a bank statement: each open line that names the reference of a payment of a batch is matched with it.
/// </summary>
public sealed record AutoReconcileStatementCommand : ICommand<BankReconciliationDto>, ITransactionalRequest
{
    /// <summary>Gets the statement to reconcile.</summary>
    public Optional<Guid?> BankStatementId { get; init; }
}
