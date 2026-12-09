// <copyright file="AccrualPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Accruals;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class AccrualPayloadTests
{
    [Fact]
    public async Task Store_ReadsEveryField()
    {
        var income = Guid.NewGuid();
        var balance = Guid.NewGuid();
        var costCenter = Guid.NewGuid();
        var body = $$"""{ "accrual_type": "prepaid_expense", "description": "Insurance", "total_amount": "1200.50", "coverage_start": "2026-11-01", "coverage_end": "2027-02-28", "cutoff_date": "2026-12-31", "income_statement_account_id": "{{income}}", "balance_sheet_account_id": "{{balance}}", "cost_center_id": "{{costCenter}}" }""";

        var command = await AccrualPayload.ReadStoreAsync(Json(body), new Pass<CreateAccrualCommand>(), CancellationToken.None);

        Assert.Equal(("prepaid_expense", "Insurance", 1200.5m), (command.AccrualType, command.Description, command.TotalAmount));
        Assert.Equal((new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28), new DateOnly(2026, 12, 31)), (command.CoverageStart, command.CoverageEnd, command.CutoffDate));
        Assert.Equal((income, balance, costCenter), (command.IncomeStatementAccountId, command.BalanceSheetAccountId, command.CostCenterId));
    }

    [Fact]
    public async Task Store_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await AccrualPayload.ReadStoreAsync(Json("{}"), new Pass<CreateAccrualCommand>(), CancellationToken.None);

        Assert.Equal(new CreateAccrualCommand(), command);
    }

    [Fact]
    public async Task Store_ReportsEveryTypeErrorAtOnce()
    {
        const string body = /*lang=json,strict*/ """{ "accrual_type": 5, "total_amount": "many", "coverage_start": "yesterday", "income_statement_account_id": "nope", "cost_center_id": 1 }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => AccrualPayload.ReadStoreAsync(Json(body), new Pass<CreateAccrualCommand>(), CancellationToken.None));

        Assert.Equal(["accrual_type", "cost_center_id", "coverage_start", "income_statement_account_id", "total_amount"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Preview_ReadsEveryField()
    {
        var year = Guid.NewGuid();
        var body = $$"""{ "total_amount": 100, "competence_start_date": "2026-01-01", "competence_end_date": "2026-12-31", "direction": "cost", "accrual_type": "accrued_expense", "document_date": "2026-11-15", "fiscal_year_id": "{{year}}", "year": "2026", "cutoff_date": "2026-06-30" }""";

        var query = await AccrualPayload.ReadPreviewAsync(Json(body), new Pass<PreviewAccrualQuery>(), CancellationToken.None);

        Assert.Equal((100m, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "cost", "accrued_expense"), (query.TotalAmount, query.CompetenceStartDate, query.CompetenceEndDate, query.Direction, query.AccrualType));
        Assert.Equal((new DateOnly(2026, 11, 15), year, 2026, new DateOnly(2026, 6, 30)), (query.DocumentDate, query.FiscalYearId, query.Year, query.CutoffDate));
    }

    [Fact]
    public async Task Preview_ReportsTheTypeErrors()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccrualPayload.ReadPreviewAsync(Json(/*lang=json,strict*/ """{ "total_amount": "x", "year": "2026.5", "document_date": 3 }"""), new Pass<PreviewAccrualQuery>(), CancellationToken.None));

        Assert.Equal(["document_date", "total_amount", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Closing_ReadsTheSelectionTheAccountsAndTheReversalFlag()
    {
        var line = Guid.NewGuid();
        var account = Guid.NewGuid();
        var body = $$"""{ "fiscal_year_id": null, "year": 2026, "item_keys": [ { "source_type": "sales_invoice_line", "source_line_id": "{{line}}" }, 5 ], "balance_sheet_accounts": { "prepaid_expense": "{{account}}", "deferred_revenue": null }, "auto_generate_reversals": "1" }""";

        var command = await AccrualPayload.ReadClosingAsync(Json(body), new Pass<GenerateAccrualClosingEntriesCommand>(), CancellationToken.None);

        Assert.Equal((null, 2026, true), (command.FiscalYearId, command.Year, command.AutoGenerateReversals));
        Assert.Equal([new AccrualItemKey("sales_invoice_line", line), new AccrualItemKey(null, null)], command.ItemKeys);
        Assert.Equal(account, command.BalanceSheetAccounts!["prepaid_expense"]);
        Assert.Null(command.BalanceSheetAccounts["deferred_revenue"]);
    }

    [Fact]
    public async Task Closing_WithoutTheOptionalFieldsReadsNullsAndNoReversals()
    {
        var command = await AccrualPayload.ReadClosingAsync(Json("{}"), new Pass<GenerateAccrualClosingEntriesCommand>(), CancellationToken.None);

        Assert.Null(command.ItemKeys);
        Assert.Null(command.BalanceSheetAccounts);
        Assert.False(command.AutoGenerateReversals);
    }

    [Fact]
    public async Task Closing_NullSelectionsReadAsNull()
    {
        var command = await AccrualPayload.ReadClosingAsync(Json(/*lang=json,strict*/ """{ "item_keys": null, "balance_sheet_accounts": null, "auto_generate_reversals": null }"""), new Pass<GenerateAccrualClosingEntriesCommand>(), CancellationToken.None);

        Assert.Null(command.ItemKeys);
        Assert.Null(command.BalanceSheetAccounts);
        Assert.False(command.AutoGenerateReversals);
    }

    [Fact]
    public async Task Closing_ReportsTheTypeErrorsOfTheSelectionAndTheAccounts()
    {
        const string body = /*lang=json,strict*/ """{ "item_keys": [ { "source_type": 1, "source_line_id": "nope" } ], "balance_sheet_accounts": { "prepaid_expense": "nope" }, "auto_generate_reversals": "maybe" }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => AccrualPayload.ReadClosingAsync(Json(body), new Pass<GenerateAccrualClosingEntriesCommand>(), CancellationToken.None));

        Assert.Equal(["auto_generate_reversals", "balance_sheet_accounts.prepaid_expense", "item_keys.0.source_line_id", "item_keys.0.source_type"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Closing_ASelectionThatIsNotAListIsAnError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccrualPayload.ReadClosingAsync(Json(/*lang=json,strict*/ """{ "item_keys": 5, "balance_sheet_accounts": "x" }"""), new Pass<GenerateAccrualClosingEntriesCommand>(), CancellationToken.None));

        Assert.Equal(["balance_sheet_accounts", "item_keys"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Reversals_ReadsTheAccrualsAndTheDate()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var body = $$"""{ "year": 2026, "accrual_ids": ["{{first}}", "{{second}}"], "reversal_date": "2027-01-01" }""";

        var command = await AccrualPayload.ReadReversalsAsync(Json(body), new Pass<GenerateAccrualReversalsCommand>(), CancellationToken.None);

        Assert.Equal([first, second], command.AccrualIds);
        Assert.Equal((2026, new DateOnly(2027, 1, 1)), (command.Year, command.ReversalDate));
    }

    [Fact]
    public async Task Reversals_WithoutTheOptionalFieldsReadNulls()
    {
        var command = await AccrualPayload.ReadReversalsAsync(Json(/*lang=json,strict*/ """{ "accrual_ids": null }"""), new Pass<GenerateAccrualReversalsCommand>(), CancellationToken.None);

        Assert.Null(command.AccrualIds);
        Assert.Null(command.ReversalDate);
    }

    [Fact]
    public async Task Reversals_ReportsAMalformedIdentifierAndAListThatIsNotAList()
    {
        var malformed = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccrualPayload.ReadReversalsAsync(Json($$"""{ "accrual_ids": ["{{Guid.NewGuid()}}", "nope", 5] }"""), new Pass<GenerateAccrualReversalsCommand>(), CancellationToken.None));
        var notAList = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccrualPayload.ReadReversalsAsync(Json(/*lang=json,strict*/ """{ "accrual_ids": "x", "reversal_date": "soon" }"""), new Pass<GenerateAccrualReversalsCommand>(), CancellationToken.None));

        Assert.Equal(["accrual_ids.1", "accrual_ids.2"], malformed.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["accrual_ids", "reversal_date"], notAList.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Summary_ReadsEveryFilterOfTheQueryString()
    {
        var year = Guid.NewGuid();
        var account = Guid.NewGuid();
        var query = Query(("fiscal_year_id", year.ToString("D")), ("year", "2026"), ("accrual_type", "prepaid_expense"), ("account_id", account.ToString("D")), ("source_type", "journal_line"), ("status", "calculated"), ("competence_from", "2026-01-01"), ("competence_to", "2026-12-31"), ("search", " rent "));

        var summary = AccrualPayload.ReadSummary(query);

        Assert.Equal((year, 2026, "prepaid_expense", account), (summary.FiscalYearId, summary.Year, summary.AccrualType, summary.AccountId));
        Assert.Equal(("journal_line", "calculated", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "rent"), (summary.SourceType, summary.Status, summary.CompetenceFrom, summary.CompetenceTo, summary.Search));
    }

    [Fact]
    public void Summary_WithoutFiltersReadsNulls()
    {
        var summary = AccrualPayload.ReadSummary(new QueryCollection());

        Assert.Equal(new GetAccrualSummaryQuery(), summary);
    }

    [Fact]
    public void Summary_ReportsTheTypeErrorsOfTheQueryString()
    {
        var error = Assert.Throws<RequestValidationException>(() => AccrualPayload.ReadSummary(Query(("fiscal_year_id", "nope"), ("year", "x"), ("competence_from", "01/01/2026"))));

        Assert.Equal(["competence_from", "fiscal_year_id", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Export_ReadsTheFiltersAndTheFormat()
    {
        var export = AccrualPayload.ReadExport(Query(("year", "2026"), ("format", "xlsx"), ("status", "reversal_posted"), ("source_type", "manual"), ("search", "x")));

        Assert.Equal((2026, "xlsx", "reversal_posted", "manual", "x"), (export.Year, export.Format, export.Status, export.SourceType, export.Search));
    }

    [Fact]
    public void Export_ReportsTheTypeErrors() =>
        Assert.Throws<RequestValidationException>(() => AccrualPayload.ReadExport(Query(("account_id", "nope"))));

    [Fact]
    public void ReadFilters_RejectsANullReader() =>
        Assert.Throws<ArgumentNullException>(() => AccrualPayload.ReadFilters(null!, out _));

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));

    private sealed class Pass<T> : AbstractValidator<T>;
}
