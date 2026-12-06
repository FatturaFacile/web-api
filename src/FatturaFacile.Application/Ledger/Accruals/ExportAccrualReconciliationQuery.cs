// <copyright file="ExportAccrualReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Exports the auditor reconciliation worksheet of the accruals schedule (Laravel "AccrualController@exportReconciliation").
/// </summary>
public sealed record ExportAccrualReconciliationQuery : AccrualSummaryFilters, IQuery<LedgerExportFile>
{
    /// <summary>
    /// Gets the format: csv (the default) or xlsx.
    /// </summary>
    public string? Format { get; init; }
}
