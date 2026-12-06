// <copyright file="VatPeriodicitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatPeriodicitiesTests
{
    [Fact]
    public void Vocabulary_MatchesLaravel()
    {
        Assert.Equal(["monthly", "quarterly", "semiannual"], VatPeriodicities.All);
        Assert.Equal(["effective", "net_tax_rate", "flat_tax_rate"], VatPeriodicities.Regimes);
        Assert.Equal(["agreed", "received"], VatPeriodicities.Bases);
    }
}
