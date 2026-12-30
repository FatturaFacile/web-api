// <copyright file="GetPeriodsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Lists the accounting periods.
/// </summary>
public sealed record GetPeriodsQuery : IQuery<IReadOnlyList<AccountingPeriodDto>>
{
    /// <summary>Gets the fiscal year to filter by.</summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>Gets the ledger to filter by.</summary>
    public string? LedgerType { get; init; }

    /// <summary>Gets the status to filter by.</summary>
    public string? Status { get; init; }
}
