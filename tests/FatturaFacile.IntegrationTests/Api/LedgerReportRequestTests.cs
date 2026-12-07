// <copyright file="LedgerReportRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerReportRequestTests
{
    [Fact]
    public void TrialBalance_ReadsEveryParameter()
    {
        var center = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var project = Guid.NewGuid();

        var query = LedgerReportRequest.ReadTrialBalance(Query(("from", "2026-01-01"), ("to", "2026-03-31"), ("compare_from", "2025-01-01"), ("compare_to", "2025-03-31"), ("cost_center_id", center.ToString("D")), ("profit_center_id", profit.ToString("D")), ("project_id", project.ToString("D")), ("ledger", "tax"), ("columns", "2"), ("presentation_currency", "usd")));

        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), new DateOnly(2025, 1, 1), new DateOnly(2025, 3, 31)), (query.From, query.To, query.CompareFrom, query.CompareTo));
        Assert.Equal((center, profit, project), (query.CostCenterId, query.ProfitCenterId, query.ProjectId));
        Assert.Equal(("tax", 2, "usd"), (query.Ledger, query.Columns, query.PresentationCurrency));
    }

    [Fact]
    public void TrialBalance_WithoutParametersReadsNulls() =>
        Assert.Equal(new FatturaFacile.Application.Ledger.Reports.GetTrialBalanceReportQuery(), LedgerReportRequest.ReadTrialBalance(new QueryCollection()));

    [Fact]
    public void TrialBalance_ReportsEveryTypeError()
    {
        var error = Assert.Throws<RequestValidationException>(() => LedgerReportRequest.ReadTrialBalance(Query(("from", "x"), ("to", "y"), ("compare_from", "1/1/2026"), ("compare_to", "z"), ("cost_center_id", "a"), ("profit_center_id", "b"), ("project_id", "c"), ("columns", "d"))));

        Assert.Equal(["columns", "compare_from", "compare_to", "cost_center_id", "from", "profit_center_id", "project_id", "to"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void IncomeStatement_ReadsEveryParameter()
    {
        var center = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var project = Guid.NewGuid();

        var query = LedgerReportRequest.ReadIncomeStatement(Query(("from", "2026-01-01"), ("to", "2026-03-31"), ("compare_from", "2025-01-01"), ("compare_to", "2025-03-31"), ("cost_center_id", center.ToString("D")), ("profit_center_id", profit.ToString("D")), ("project_id", project.ToString("D")), ("ledger", "ifrs"), ("columns", "4"), ("presentation_currency", "chf")));

        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), new DateOnly(2025, 1, 1), new DateOnly(2025, 3, 31)), (query.From, query.To, query.CompareFrom, query.CompareTo));
        Assert.Equal((center, profit, project), (query.CostCenterId, query.ProfitCenterId, query.ProjectId));
        Assert.Equal(("ifrs", 4, "chf"), (query.Ledger, query.Columns, query.PresentationCurrency));
    }

    [Fact]
    public void IncomeStatement_ReportsTypeErrorsAndReadsNullsWithoutParameters()
    {
        var error = Assert.Throws<RequestValidationException>(() => LedgerReportRequest.ReadIncomeStatement(Query(("from", "x"), ("project_id", "c"))));
        var none = LedgerReportRequest.ReadIncomeStatement(new QueryCollection());

        Assert.Equal(["from", "project_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(new FatturaFacile.Application.Ledger.Reports.GetIncomeStatementReportQuery(), none);
    }

    [Fact]
    public void BalanceSheet_ReadsEveryParameterAndReportsTypeErrors()
    {
        var query = LedgerReportRequest.ReadBalanceSheet(Query(("as_of", "2026-03-31"), ("compare_as_of", "2025-03-31"), ("presentation_currency", "eur")));
        var error = Assert.Throws<RequestValidationException>(() => LedgerReportRequest.ReadBalanceSheet(Query(("as_of", "x"), ("compare_as_of", "y"))));
        var none = LedgerReportRequest.ReadBalanceSheet(new QueryCollection());

        Assert.Equal((new DateOnly(2026, 3, 31), new DateOnly(2025, 3, 31), "eur"), (query.AsOf, query.CompareAsOf, query.PresentationCurrency));
        Assert.Equal(["as_of", "compare_as_of"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(new FatturaFacile.Application.Ledger.Reports.GetBalanceSheetReportQuery(), none);
    }

    [Fact]
    public void AccountLedger_ReadsEveryParameter()
    {
        var account = Guid.NewGuid();
        var center = Guid.NewGuid();
        var profit = Guid.NewGuid();
        var project = Guid.NewGuid();

        var query = LedgerReportRequest.ReadAccountLedger(Query(("account_id", account.ToString("D")), ("from", "2026-01-01"), ("to", "2026-03-31"), ("page", "2"), ("per_page", "50"), ("cost_center_id", center.ToString("D")), ("profit_center_id", profit.ToString("D")), ("project_id", project.ToString("D")), ("ledger", "tax")));

        Assert.Equal((account, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), 2, 50), (query.AccountId, query.From, query.To, query.Page, query.PerPage));
        Assert.Equal((center, profit, project, "tax"), (query.CostCenterId, query.ProfitCenterId, query.ProjectId, query.Ledger));
    }

    [Fact]
    public void AccountLedger_ReportsTypeErrorsAndReadsNullsWithoutParameters()
    {
        var error = Assert.Throws<RequestValidationException>(() => LedgerReportRequest.ReadAccountLedger(Query(("account_id", "a"), ("from", "b"), ("to", "c"), ("page", "d"), ("per_page", "e"), ("cost_center_id", "f"), ("profit_center_id", "g"), ("project_id", "h"))));
        var none = LedgerReportRequest.ReadAccountLedger(new QueryCollection());

        Assert.Equal(["account_id", "cost_center_id", "from", "page", "per_page", "profit_center_id", "project_id", "to"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(new FatturaFacile.Application.Ledger.Reports.GetAccountLedgerReportQuery(), none);
    }

    [Fact]
    public void Dimensions_ReadsEveryParameterAndReportsTypeErrors()
    {
        var query = LedgerReportRequest.ReadDimensions(Query(("dimension", "project"), ("from", "2026-01-01"), ("to", "2026-03-31")));
        var error = Assert.Throws<RequestValidationException>(() => LedgerReportRequest.ReadDimensions(Query(("from", "x"), ("to", "y"))));
        var none = LedgerReportRequest.ReadDimensions(new QueryCollection());

        Assert.Equal(("project", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), (query.Dimension, query.From, query.To));
        Assert.Equal(["from", "to"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(new FatturaFacile.Application.Ledger.Reports.GetDimensionReportQuery(), none);
    }

    [Fact]
    public void AuditTrail_ReadsEveryParameterAndReportsTypeErrors()
    {
        var query = LedgerReportRequest.ReadAuditTrail(Query(("from", "2026-01-01"), ("to", "2026-03-31"), ("format", "json")));
        var error = Assert.Throws<RequestValidationException>(() => LedgerReportRequest.ReadAuditTrail(Query(("from", "x"), ("to", "y"))));
        var none = LedgerReportRequest.ReadAuditTrail(new QueryCollection());

        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), "json"), (query.From, query.To, query.Format));
        Assert.Equal(["from", "to"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(new FatturaFacile.Application.Ledger.AuditTrail.ExportAuditTrailQuery(), none);
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
