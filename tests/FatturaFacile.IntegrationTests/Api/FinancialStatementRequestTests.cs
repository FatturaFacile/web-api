// <copyright file="FinancialStatementRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class FinancialStatementRequestTests
{
    private static readonly Guid Id = Guid.NewGuid();

    [Fact]
    public void PeriodStatements_ReadThePeriodAndTheCurrency()
    {
        var query = Query(("fiscal_period_id", Id.ToString("D")), ("presentation_currency", "usd"));

        var trial = FinancialStatementRequest.ReadTrialBalance(query);
        var income = FinancialStatementRequest.ReadIncomeStatement(query);
        var balance = FinancialStatementRequest.ReadBalanceSheet(query);
        var cash = FinancialStatementRequest.ReadCashFlowPreparation(query);

        Assert.Equal((Id, "usd"), (trial.FiscalPeriodId, trial.PresentationCurrency));
        Assert.Equal((Id, "usd"), (income.FiscalPeriodId, income.PresentationCurrency));
        Assert.Equal((Id, "usd"), (balance.FiscalPeriodId, balance.PresentationCurrency));
        Assert.Equal((Id, "usd"), (cash.FiscalPeriodId, cash.PresentationCurrency));
    }

    [Fact]
    public void YearStatements_ReadTheFiscalYear()
    {
        var query = Query(("fiscal_year_id", Id.ToString("D")));

        Assert.Equal(Id, FinancialStatementRequest.ReadCashFlowStatement(query).FiscalYearId);
        Assert.Equal(Id, FinancialStatementRequest.ReadComparative(query).FiscalYearId);
        Assert.Equal(Id, FinancialStatementRequest.ReadRatios(query).FiscalYearId);
        Assert.Equal(Id, FinancialStatementRequest.ReadFec(query).FiscalYearId);
    }

    [Fact]
    public void Reclassified_ReadsTheSchemeAndTheFiscalYear()
    {
        var scheme = Guid.NewGuid();

        var query = FinancialStatementRequest.ReadReclassified(Query(("scheme_id", scheme.ToString("D")), ("fiscal_year_id", Id.ToString("D"))));

        Assert.Equal((scheme, Id), (query.SchemeId, query.FiscalYearId));
    }

    [Fact]
    public void WithoutParameters_EveryQueryReadsNulls()
    {
        var none = new QueryCollection();

        Assert.Null(FinancialStatementRequest.ReadTrialBalance(none).FiscalPeriodId);
        Assert.Null(FinancialStatementRequest.ReadIncomeStatement(none).PresentationCurrency);
        Assert.Null(FinancialStatementRequest.ReadBalanceSheet(none).FiscalPeriodId);
        Assert.Null(FinancialStatementRequest.ReadCashFlowPreparation(none).FiscalPeriodId);
        Assert.Null(FinancialStatementRequest.ReadCashFlowStatement(none).FiscalYearId);
        Assert.Null(FinancialStatementRequest.ReadComparative(none).FiscalYearId);
        Assert.Null(FinancialStatementRequest.ReadRatios(none).FiscalYearId);
        Assert.Null(FinancialStatementRequest.ReadFec(none).FiscalYearId);
        Assert.Null(FinancialStatementRequest.ReadReclassified(none).SchemeId);
    }

    [Fact]
    public void PeriodStatements_ReportAValueThatIsNotAUuid()
    {
        var query = Query(("fiscal_period_id", "nope"));

        Assert.All(
            new Action[]
            {
                () => FinancialStatementRequest.ReadTrialBalance(query),
                () => FinancialStatementRequest.ReadIncomeStatement(query),
                () => FinancialStatementRequest.ReadBalanceSheet(query),
                () => FinancialStatementRequest.ReadCashFlowPreparation(query),
            },
            read => Assert.Equal("fiscal_period_id", Assert.Single(Assert.Throws<RequestValidationException>(read).Errors).Key));
    }

    [Fact]
    public void YearStatements_ReportAValueThatIsNotAUuid()
    {
        var query = Query(("fiscal_year_id", "nope"), ("scheme_id", "bad"));

        Assert.All(
            new Action[]
            {
                () => FinancialStatementRequest.ReadCashFlowStatement(query),
                () => FinancialStatementRequest.ReadComparative(query),
                () => FinancialStatementRequest.ReadRatios(query),
                () => FinancialStatementRequest.ReadFec(query),
            },
            read => Assert.Equal("fiscal_year_id", Assert.Single(Assert.Throws<RequestValidationException>(read).Errors).Key));
        Assert.Equal(["fiscal_year_id", "scheme_id"], Assert.Throws<RequestValidationException>(() => FinancialStatementRequest.ReadReclassified(query)).Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
