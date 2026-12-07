// <copyright file="CountryVatLedgerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatLedgerTests
{
    [Fact]
    public void Ledger_KeepsTheRowsAndTheConfiguration()
    {
        var output = CountryReturnHarness.Row(new DateOnly(2026, 3, 1), 10m, 0m, 100m, 10m);

        var ledger = new CountryVatLedger([output], [], Configured: true);

        Assert.Same(output, Assert.Single(ledger.OutputRows));
        Assert.Empty(ledger.InputRows);
        Assert.True(ledger.Configured);
    }
}
