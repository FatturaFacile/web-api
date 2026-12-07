// <copyright file="GetCashFlowPreparationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the cash flow preparation of a fiscal period (Laravel "FinancialStatementController@cashFlow").
/// </summary>
public sealed record GetCashFlowPreparationQuery : IQuery<CashFlowDto>, IPeriodStatementQuery
{
    /// <inheritdoc/>
    public Guid? FiscalPeriodId { get; init; }

    /// <inheritdoc/>
    public string? PresentationCurrency { get; init; }
}
