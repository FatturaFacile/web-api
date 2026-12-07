// <copyright file="VatLedgerRowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatLedgerRowTests
{
    [Fact]
    public void Amounts_AreTheNetOfTheSideTheAccountBelongsTo()
    {
        var row = new VatLedgerRow(Guid.NewGuid(), new DateOnly(2026, 3, 1), "E1", 1, Guid.NewGuid(), "2200", "Sale", 10m, 35m, null, 100m, 22m, "standard");

        Assert.Equal((25m, -25m), (row.OutputAmount, row.InputAmount));
    }
}
