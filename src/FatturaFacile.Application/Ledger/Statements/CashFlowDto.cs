// <copyright file="CashFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// The cash flow statement of a fiscal period or year by the indirect method: net income adjusted for the movement of the
/// non-cash expenses and of the balance sheet accounts, grouped by their reporting class.
/// </summary>
/// <param name="FiscalPeriodId">The fiscal period, for the statement of a period.</param>
/// <param name="FiscalYearId">The fiscal year, for the statement of a year.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="PresentationCurrency">The currency of the amounts.</param>
/// <param name="PresentationRate">The rate of the presentation currency with six decimals; <see langword="null"/> when nothing is translated.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="NetIncome">The net income of the range with four decimals.</param>
/// <param name="Operating">The operating activities: net income, non-cash expenses, receivables, inventory, other current assets and current liabilities.</param>
/// <param name="Investing">The investing activities: non-current assets, and the counterpart of the non-cash expenses.</param>
/// <param name="Financing">The financing activities: non-current liabilities and equity.</param>
/// <param name="NetCashChange">The operating, investing and financing totals together, with four decimals.</param>
/// <param name="OpeningCash">The balance of the cash accounts before the range with four decimals.</param>
/// <param name="ClosingCash">The opening cash and the movement of the cash accounts with four decimals.</param>
/// <param name="CashMovement">The movement the cash accounts really had in the range with four decimals.</param>
/// <param name="Unclassified">The effect on cash of the balance sheet accounts without a reporting class, with four decimals.</param>
/// <param name="IsReconciled">Whether the net cash change equals the movement of the cash accounts.</param>
public sealed record CashFlowDto(
    Guid? FiscalPeriodId,
    Guid? FiscalYearId,
    string Currency,
    string PresentationCurrency,
    string? PresentationRate,
    string From,
    string To,
    string NetIncome,
    CashFlowSectionDto Operating,
    CashFlowSectionDto Investing,
    CashFlowSectionDto Financing,
    string NetCashChange,
    string OpeningCash,
    string ClosingCash,
    string CashMovement,
    string Unclassified,
    bool IsReconciled);
