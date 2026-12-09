// <copyright file="SyncCommissionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Accrues the invoices issued in a period and re-reads the collections and reconciliations of the commissions that are not fully
/// released. Each invoice is synchronised in a transaction of its own, like the PHP does.
/// </summary>
public sealed record SyncCommissionsCommand : ICommand<SyncCommissionsResultDto>
{
    /// <summary>Gets the first day of the period; the period is skipped when it or its end is missing.</summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public Optional<DateOnly?> To { get; init; }
}
