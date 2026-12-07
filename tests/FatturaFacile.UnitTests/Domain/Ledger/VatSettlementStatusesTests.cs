// <copyright file="VatSettlementStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatSettlementStatusesTests
{
    [Fact]
    public void All_ListsTheThreeStatusesInOrder() =>
        Assert.Equal(["calculated", "posted", "paid"], VatSettlementStatuses.All);
}
