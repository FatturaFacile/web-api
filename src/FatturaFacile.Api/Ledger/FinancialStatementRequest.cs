// <copyright file="FinancialStatementRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Fec;
using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the query strings of the financial statements and of the FEC export (Laravel "FinancialStatementController",
/// "FinancialAnalysisController" and "LocalizationPackController@fec"). A value that is not a UUID is reported under its field; a
/// missing one is reported by the validator of the query.
/// </summary>
public static class FinancialStatementRequest
{
    /// <summary>
    /// Reads the query string of the trial balance of a period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetPeriodTrialBalanceQuery ReadTrialBalance(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetPeriodTrialBalanceQuery { FiscalPeriodId = reader.ReadGuid("fiscal_period_id"), PresentationCurrency = reader.ReadString("presentation_currency") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the income statement of a period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetPeriodIncomeStatementQuery ReadIncomeStatement(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetPeriodIncomeStatementQuery { FiscalPeriodId = reader.ReadGuid("fiscal_period_id"), PresentationCurrency = reader.ReadString("presentation_currency") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the balance sheet of a period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetPeriodBalanceSheetQuery ReadBalanceSheet(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetPeriodBalanceSheetQuery { FiscalPeriodId = reader.ReadGuid("fiscal_period_id"), PresentationCurrency = reader.ReadString("presentation_currency") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the cash flow preparation of a period ("fiscal_period_id", "presentation_currency").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetCashFlowPreparationQuery ReadCashFlowPreparation(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetCashFlowPreparationQuery { FiscalPeriodId = reader.ReadGuid("fiscal_period_id"), PresentationCurrency = reader.ReadString("presentation_currency") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the cash flow statement of a year ("fiscal_year_id").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetCashFlowStatementQuery ReadCashFlowStatement(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetCashFlowStatementQuery { FiscalYearId = reader.ReadGuid("fiscal_year_id") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the comparative statements of a year ("fiscal_year_id").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetComparativeStatementsQuery ReadComparative(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetComparativeStatementsQuery { FiscalYearId = reader.ReadGuid("fiscal_year_id") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the financial ratios of a year ("fiscal_year_id").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetFinancialRatiosQuery ReadRatios(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetFinancialRatiosQuery { FiscalYearId = reader.ReadGuid("fiscal_year_id") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the reclassified statement ("scheme_id", "fiscal_year_id").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetReclassifiedStatementQuery ReadReclassified(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetReclassifiedStatementQuery { SchemeId = reader.ReadGuid("scheme_id"), FiscalYearId = reader.ReadGuid("fiscal_year_id") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the FEC export ("fiscal_year_id").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ExportFecQuery ReadFec(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ExportFecQuery { FiscalYearId = reader.ReadGuid("fiscal_year_id") };
        reader.ThrowIfInvalid();
        return result;
    }
}
