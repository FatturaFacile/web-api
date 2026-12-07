// <copyright file="IntercompanyReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The reconciliation of the intercompany balances of a group at the end of a fiscal period (Laravel
/// "ConsolidationRunController@reconciliation").
/// </summary>
/// <param name="GroupId">The group.</param>
/// <param name="FiscalPeriodId">The fiscal period.</param>
/// <param name="GroupCurrency">The currency the balances are compared in.</param>
/// <param name="PeriodEnd">The last day of the period, as yyyy-MM-dd.</param>
/// <param name="Rows">The pairs of accounts, in the order of the relations.</param>
/// <param name="ReconciledCount">The number of pairs whose difference is within the tolerance.</param>
/// <param name="UnreconciledCount">The number of pairs whose difference is not.</param>
/// <param name="IsReconciled">Whether every pair is reconciled.</param>
public sealed record IntercompanyReconciliationDto(
    Guid GroupId,
    Guid FiscalPeriodId,
    string GroupCurrency,
    string PeriodEnd,
    IReadOnlyList<IntercompanyReconciliationRowDto> Rows,
    int ReconciledCount,
    int UnreconciledCount,
    bool IsReconciled);
