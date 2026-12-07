// <copyright file="GetAccountLedgerReportQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetAccountLedgerReportQueryHandlerTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task Handle_DefaultsToTheFirstPageOfOneHundred()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal((1, 100, 1), (report.Page, report.PerPage, report.Total));
        Assert.Equal("1100", report.AccountCode);
    }

    [Fact]
    public async Task Handle_UsesTheRequestedPageAndBook()
    {
        _ = _harness.AddPair(new DateOnly(2026, 1, 15), _harness.Cash, _harness.Sales, 100m);

        var report = await Handler().Handle(Query() with { Page = 2, PerPage = 5, Ledger = "tax" }, CancellationToken.None);

        Assert.Equal((2, 5, "tax", 0), (report.Page, report.PerPage, report.Ledger, report.Total));
    }

    [Fact]
    public async Task Handle_AnUnknownAccountIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Query() with { AccountId = Guid.NewGuid() }, CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetAccountLedgerReportQueryHandler Handler() => new(_harness.Ledger.Accounts, _harness.AccountLedger);

    private GetAccountLedgerReportQuery Query() => new() { AccountId = _harness.Cash.Id, From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 1, 31) };
}
