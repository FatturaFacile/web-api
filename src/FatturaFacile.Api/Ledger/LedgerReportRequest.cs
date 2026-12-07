// <copyright file="LedgerReportRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;
using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the query strings of the ledger reports and of the audit trail export (Laravel "LedgerReportController"). A value of the wrong
/// type (a date that is not Y-m-d, an identifier that is not a UUID, a number that is not an integer) is reported under its field; the
/// other rules are those of the query validators.
/// </summary>
public static class LedgerReportRequest
{
    /// <summary>
    /// Reads the query string of the trial balance.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The trial balance query.</returns>
    public static GetTrialBalanceReportQuery ReadTrialBalance(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetTrialBalanceReportQuery
        {
            From = reader.ReadDate("from"),
            To = reader.ReadDate("to"),
            CompareFrom = reader.ReadDate("compare_from"),
            CompareTo = reader.ReadDate("compare_to"),
            CostCenterId = reader.ReadGuid("cost_center_id"),
            ProfitCenterId = reader.ReadGuid("profit_center_id"),
            ProjectId = reader.ReadGuid("project_id"),
            Ledger = reader.ReadString("ledger"),
            Columns = reader.ReadInt("columns"),
            PresentationCurrency = reader.ReadString("presentation_currency"),
        };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the income statement.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The income statement query.</returns>
    public static GetIncomeStatementReportQuery ReadIncomeStatement(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetIncomeStatementReportQuery
        {
            From = reader.ReadDate("from"),
            To = reader.ReadDate("to"),
            CompareFrom = reader.ReadDate("compare_from"),
            CompareTo = reader.ReadDate("compare_to"),
            CostCenterId = reader.ReadGuid("cost_center_id"),
            ProfitCenterId = reader.ReadGuid("profit_center_id"),
            ProjectId = reader.ReadGuid("project_id"),
            Ledger = reader.ReadString("ledger"),
            Columns = reader.ReadInt("columns"),
            PresentationCurrency = reader.ReadString("presentation_currency"),
        };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the balance sheet.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The balance sheet query.</returns>
    public static GetBalanceSheetReportQuery ReadBalanceSheet(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetBalanceSheetReportQuery
        {
            AsOf = reader.ReadDate("as_of"),
            CompareAsOf = reader.ReadDate("compare_as_of"),
            PresentationCurrency = reader.ReadString("presentation_currency"),
        };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the account ledger.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The account ledger query.</returns>
    public static GetAccountLedgerReportQuery ReadAccountLedger(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetAccountLedgerReportQuery
        {
            AccountId = reader.ReadGuid("account_id"),
            From = reader.ReadDate("from"),
            To = reader.ReadDate("to"),
            Page = reader.ReadInt("page"),
            PerPage = reader.ReadInt("per_page"),
            CostCenterId = reader.ReadGuid("cost_center_id"),
            ProfitCenterId = reader.ReadGuid("profit_center_id"),
            ProjectId = reader.ReadGuid("project_id"),
            Ledger = reader.ReadString("ledger"),
        };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the dimension report.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The dimension report query.</returns>
    public static GetDimensionReportQuery ReadDimensions(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetDimensionReportQuery
        {
            Dimension = reader.ReadString("dimension"),
            From = reader.ReadDate("from"),
            To = reader.ReadDate("to"),
        };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the audit trail export.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The audit trail export query.</returns>
    public static ExportAuditTrailQuery ReadAuditTrail(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ExportAuditTrailQuery
        {
            From = reader.ReadDate("from"),
            To = reader.ReadDate("to"),
            Format = reader.ReadString("format"),
        };
        reader.ThrowIfInvalid();
        return result;
    }
}
