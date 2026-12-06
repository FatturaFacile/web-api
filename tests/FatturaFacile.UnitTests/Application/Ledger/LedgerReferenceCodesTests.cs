// <copyright file="LedgerReferenceCodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerReferenceCodesTests
{
    [Fact]
    public void Lookups_ReturnTheCodeOrNull()
    {
        var vat = Guid.NewGuid();
        var cost = Guid.NewGuid();
        var codes = new LedgerReferenceCodes(new Dictionary<Guid, string> { [vat] = "V8" }, new Dictionary<Guid, string> { [cost] = "CC" });

        Assert.Equal("V8", codes.VatCode(vat));
        Assert.Equal("CC", codes.CostCenter(cost));
        Assert.Null(codes.VatCode(Guid.NewGuid()));
        Assert.Null(codes.VatCode(null));
        Assert.Null(codes.CostCenter(Guid.NewGuid()));
        Assert.Null(codes.CostCenter(null));
    }

    [Fact]
    public void Empty_HasNoCodes()
    {
        Assert.Empty(LedgerReferenceCodes.Empty.VatCodes);
        Assert.Empty(LedgerReferenceCodes.Empty.CostCenters);
    }
}
