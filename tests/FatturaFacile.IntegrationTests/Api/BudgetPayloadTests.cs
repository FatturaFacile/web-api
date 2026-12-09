// <copyright file="BudgetPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Budgets;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class BudgetPayloadTests
{
    [Fact]
    public async Task Store_ReadsEveryField()
    {
        var year = Guid.NewGuid();
        var body = $$"""{ "fiscal_year_id": "{{year}}", "name": "Plan", "notes": "Draft" }""";

        var command = await BudgetPayload.ReadStoreAsync(Json(body), new Pass<CreateLedgerBudgetCommand>(), CancellationToken.None);

        Assert.Equal((year, "Plan", "Draft"), (command.FiscalYearId, command.Name, command.Notes));
    }

    [Fact]
    public async Task Store_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await BudgetPayload.ReadStoreAsync(Json("{}"), new Pass<CreateLedgerBudgetCommand>(), CancellationToken.None);

        Assert.Equal(new CreateLedgerBudgetCommand(), command);
    }

    [Fact]
    public async Task Store_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            BudgetPayload.ReadStoreAsync(Json(/*lang=json,strict*/ """{ "fiscal_year_id": 5, "name": 1, "notes": [] }"""), new Pass<CreateLedgerBudgetCommand>(), CancellationToken.None));

        Assert.Equal(["fiscal_year_id", "name", "notes"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Lines_ReadsTheBudgetAndEveryLine()
    {
        var id = Guid.NewGuid();
        var account = Guid.NewGuid();
        var center = Guid.NewGuid();
        var body = $$"""{ "lines": [ { "account_id": "{{account}}", "cost_center_id": "{{center}}", "period_number": 3, "amount": "12.5" }, { "account_id": "{{account}}", "period_number": "4", "amount": 7 } ] }""";

        var command = await BudgetPayload.ReadLinesAsync(id, Json(body), new Pass<SetLedgerBudgetLinesCommand>(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(new LedgerBudgetLineInput(account, center, 3, 12.5m), command.Lines![0]);
        Assert.Equal(new LedgerBudgetLineInput(account, null, 4, 7m), command.Lines[1]);
    }

    [Fact]
    public async Task Lines_WithoutALineListReadNull()
    {
        var absent = await BudgetPayload.ReadLinesAsync(Guid.NewGuid(), Json("{}"), new Pass<SetLedgerBudgetLinesCommand>(), CancellationToken.None);
        var nothing = await BudgetPayload.ReadLinesAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "lines": null }"""), new Pass<SetLedgerBudgetLinesCommand>(), CancellationToken.None);

        Assert.Null(absent.Lines);
        Assert.Null(nothing.Lines);
    }

    [Fact]
    public async Task Lines_ReportTheTypeErrorsUnderTheIndexOfTheLine()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            BudgetPayload.ReadLinesAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "lines": [ { "account_id": "nope", "cost_center_id": 1, "period_number": "x", "amount": "y" } ] }"""), new Pass<SetLedgerBudgetLinesCommand>(), CancellationToken.None));
        var notAList = await Assert.ThrowsAsync<RequestValidationException>(() =>
            BudgetPayload.ReadLinesAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "lines": "x" }"""), new Pass<SetLedgerBudgetLinesCommand>(), CancellationToken.None));

        Assert.Equal(["lines.0.account_id", "lines.0.amount", "lines.0.cost_center_id", "lines.0.period_number"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["lines"], notAList.Errors.Keys);
    }

    [Fact]
    public void List_ReadsTheFiscalYearFilter()
    {
        var year = Guid.NewGuid();

        var query = BudgetPayload.ReadList(Query(("fiscal_year_id", year.ToString("D"))), GridRequest.Default);
        var none = BudgetPayload.ReadList(new QueryCollection(), GridRequest.Default);

        Assert.Equal(year, query.FiscalYearId);
        Assert.Null(none.FiscalYearId);
        Assert.Same(GridRequest.Default, none.Grid);
    }

    [Fact]
    public void List_RejectsAnIdentifierThatIsNotAUuid() =>
        Assert.Throws<RequestValidationException>(() => BudgetPayload.ReadList(Query(("fiscal_year_id", "nope")), GridRequest.Default));

    [Fact]
    public void Variance_ReadsThePeriodsAndTheCostCenter()
    {
        var id = Guid.NewGuid();
        var center = Guid.NewGuid();

        var query = BudgetPayload.ReadVariance(id, Query(("period_from", "2"), ("period_to", "6"), ("cost_center_id", center.ToString("D"))));
        var none = BudgetPayload.ReadVariance(id, new QueryCollection());

        Assert.Equal(new GetLedgerBudgetVarianceQuery(id, 2, 6, center), query);
        Assert.Equal(new GetLedgerBudgetVarianceQuery(id, null, null, null), none);
    }

    [Fact]
    public void Variance_ReportsTypeErrors()
    {
        var error = Assert.Throws<RequestValidationException>(() => BudgetPayload.ReadVariance(Guid.NewGuid(), Query(("period_from", "a"), ("period_to", "b"), ("cost_center_id", "c"))));

        Assert.Equal(["cost_center_id", "period_from", "period_to"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Forecast_ReadsThePeriodAndTheMethod()
    {
        var id = Guid.NewGuid();

        var query = BudgetPayload.ReadForecast(id, Query(("as_of_period", "5"), ("method", " run_rate ")));
        var none = BudgetPayload.ReadForecast(id, new QueryCollection());

        Assert.Equal(new GetLedgerBudgetRollingForecastQuery(id, 5, "run_rate"), query);
        Assert.Equal(new GetLedgerBudgetRollingForecastQuery(id, null, null), none);
    }

    [Fact]
    public void Forecast_RejectsAPeriodThatIsNotAnInteger() =>
        Assert.Throws<RequestValidationException>(() => BudgetPayload.ReadForecast(Guid.NewGuid(), Query(("as_of_period", "1.5"))));

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));

    private sealed class Pass<T> : AbstractValidator<T>;
}
