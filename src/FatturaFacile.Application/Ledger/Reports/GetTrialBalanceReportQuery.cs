// <copyright file="GetTrialBalanceReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Reads the trial balance of a range of dates (Laravel "LedgerReportController@trialBalance").
/// </summary>
public sealed record GetTrialBalanceReportQuery : IQuery<TrialBalanceReportDto>, ILedgerRangeReport
{
    /// <inheritdoc/>
    public DateOnly? From { get; init; }

    /// <inheritdoc/>
    public DateOnly? To { get; init; }

    /// <inheritdoc/>
    public DateOnly? CompareFrom { get; init; }

    /// <inheritdoc/>
    public DateOnly? CompareTo { get; init; }

    /// <inheritdoc/>
    public Guid? CostCenterId { get; init; }

    /// <inheritdoc/>
    public Guid? ProfitCenterId { get; init; }

    /// <inheritdoc/>
    public Guid? ProjectId { get; init; }

    /// <inheritdoc/>
    public string? Ledger { get; init; }

    /// <inheritdoc/>
    public int? Columns { get; init; }

    /// <inheritdoc/>
    public string? PresentationCurrency { get; init; }
}
