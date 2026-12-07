// <copyright file="GeneralLedgerDateFormatsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GeneralLedgerDateFormatsTests
{
    [Fact]
    public void Values_ListsTheTwoFormats() =>
        Assert.Equal(["iso", "european"], GeneralLedgerDateFormats.Values);

    [Theory]
    [InlineData(null, "2026-03-05")]
    [InlineData("iso", "2026-03-05")]
    [InlineData("unknown", "2026-03-05")]
    [InlineData("european", "05/03/2026")]
    public void Format_WritesTheDayInTheFormat(string? format, string expected) =>
        Assert.Equal(expected, GeneralLedgerDateFormats.Format(new DateOnly(2026, 3, 5), format));
}
