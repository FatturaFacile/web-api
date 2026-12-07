// <copyright file="AccountReportingClassesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountReportingClassesTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task LoadAsync_ReadsTheClassOfTheClassifiedAccountsOnly()
    {
        _harness.Reports.Cash.SetReportingClass(ReportingClasses.Cash);
        _harness.Receivable.SetReportingClass(ReportingClasses.Receivable);

        var classes = await _harness.Classes.LoadAsync(CancellationToken.None);

        Assert.Equal(2, classes.Count);
        Assert.Equal(ReportingClasses.Cash, classes[_harness.Reports.Cash.Id]);
        Assert.Equal(ReportingClasses.Receivable, classes[_harness.Receivable.Id]);
    }

    [Fact]
    public async Task LoadAsync_IsEmptyWhenNoAccountHasAClass() =>
        Assert.Empty(await _harness.Classes.LoadAsync(CancellationToken.None));
}
