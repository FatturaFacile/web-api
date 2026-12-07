// <copyright file="UsStateTaxInfoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsStateTaxInfoTests
{
    [Fact]
    public void Record_ComparesByValue()
    {
        var info = new UsStateTaxInfo("Texas", 6.25m, TaxesShipping: true);

        Assert.Equal(new UsStateTaxInfo("Texas", 6.25m, TaxesShipping: true), info);
        Assert.NotEqual(new UsStateTaxInfo("Texas", 6m, TaxesShipping: true), info);
        Assert.Equal(("Texas", 6.25m, true), (info.Name, info.RatePercent, info.TaxesShipping));
    }
}
