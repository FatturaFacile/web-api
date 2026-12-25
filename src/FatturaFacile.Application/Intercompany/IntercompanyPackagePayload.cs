// <copyright file="IntercompanyPackagePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The content of a consolidated financial statement package, stored as a snapshot.
/// </summary>
public sealed record IntercompanyPackagePayload
{
    /// <summary>Gets the standard, run and period.</summary>
    public required IntercompanyPackageMetaDto Meta { get; init; }

    /// <summary>Gets the balance sheet.</summary>
    public required IntercompanyStatementDto BalanceSheet { get; init; }

    /// <summary>Gets the income statement.</summary>
    public required IntercompanyStatementDto IncomeStatement { get; init; }

    /// <summary>Gets the cash flow statement.</summary>
    public required IntercompanyCashFlowDto CashFlow { get; init; }

    /// <summary>Gets the presentation criteria.</summary>
    public required IntercompanyPresentationDto Presentation { get; init; }

    /// <summary>Gets the shareholdings.</summary>
    public required IntercompanyShareholdingsDto Shareholdings { get; init; }

    /// <summary>Gets the non-controlling interests.</summary>
    public required IntercompanyNciScheduleDto NciSchedule { get; init; }

    /// <summary>Gets the intercompany reconciliation of the period.</summary>
    public required IntercompanyReconciliationDto ReciprocalReconciliation { get; init; }

    /// <summary>Gets the elimination journal.</summary>
    public required IntercompanyEliminationLedgerDto EliminationLedger { get; init; }

    /// <summary>Gets the translation reserve and the rates of the run.</summary>
    public required IntercompanyPackageTranslationDto Translation { get; init; }
}
