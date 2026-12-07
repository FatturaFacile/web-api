// <copyright file="GetReclassifiedStatementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetReclassifiedStatementQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_LaysAnIncomeStatementOutByTheScheme()
    {
        _harness.SeedYear();
        var scheme = AddScheme(StatementSchemeRules.IncomeStatement);
        AddRow(scheme, 2, new StatementRowDefinition("NET", "Net", StatementSchemeRules.Subtotal, null, [], [new StatementFormulaOperand("REV", null), new StatementFormulaOperand("EXP", null)]));
        AddRow(scheme, 0, new StatementRowDefinition("REV", "Revenue", StatementSchemeRules.Accounts, null, ["4"], []));
        AddRow(scheme, 1, new StatementRowDefinition("EXP", "Expenses", StatementSchemeRules.Accounts, null, ["6"], []));

        var report = await Handler().Handle(new GetReclassifiedStatementQuery { SchemeId = scheme.Id, FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal((scheme.Id, "Scheme", StatementSchemeRules.IncomeStatement, _harness.Year.Id), (report.SchemeId, report.SchemeName, report.StatementType, report.FiscalYearId));
        Assert.Equal(("2026-01-01", "2026-12-31", "EUR"), (report.From, report.To, report.Currency));
        Assert.Equal(["REV", "EXP", "NET"], report.Rows.Select(r => r.Code));
        Assert.Equal(["500.0000", "-150.0000", "350.0000"], report.Rows.Select(r => r.Amount));
    }

    [Fact]
    public async Task Handle_LaysABalanceSheetOutFromTheBeginning()
    {
        _harness.SeedYear();
        var scheme = AddScheme(StatementSchemeRules.BalanceSheet);
        AddRow(scheme, 0, new StatementRowDefinition("CASH", "Cash", StatementSchemeRules.Accounts, null, ["11"], []));

        var report = await Handler().Handle(new GetReclassifiedStatementQuery { SchemeId = scheme.Id, FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Null(report.From);
        Assert.Equal("1000.0000", Assert.Single(report.Rows).Amount);
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownSchemeOrYear()
    {
        var scheme = AddScheme(StatementSchemeRules.IncomeStatement);

        var missingScheme = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetReclassifiedStatementQuery { SchemeId = Guid.NewGuid(), FiscalYearId = _harness.Year.Id }, CancellationToken.None));
        var missingYear = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetReclassifiedStatementQuery { SchemeId = scheme.Id, FiscalYearId = Guid.NewGuid() }, CancellationToken.None));

        Assert.Equal(LedgerErrors.StatementSchemeNotFound, missingScheme.Code);
        Assert.Equal(FiscalCalendarErrors.YearNotFound, missingYear.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private StatementScheme AddScheme(string type)
    {
        var scheme = new StatementScheme("Scheme", type, description: null);
        _harness.Ledger.StatementSchemes.Items.Add(scheme);
        return scheme;
    }

    private void AddRow(StatementScheme scheme, int order, StatementRowDefinition definition) =>
        _harness.Ledger.StatementRows.Items.Add(new StatementSchemeRow(scheme.Id, order, definition));

    private GetReclassifiedStatementQueryHandler Handler() =>
        new(_harness.Calendar, _harness.Ledger.StatementSchemes, _harness.Ledger.StatementRows, _harness.Reports.Reader, _harness.Reports.Journals.Currency);
}
