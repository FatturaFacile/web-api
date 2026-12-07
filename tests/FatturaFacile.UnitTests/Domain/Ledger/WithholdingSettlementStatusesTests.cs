// <copyright file="WithholdingSettlementStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class WithholdingSettlementStatusesTests
{
    [Fact]
    public void All_ListsTheTwoStatusesInOrder() =>
        Assert.Equal(["calculated", "paid"], WithholdingSettlementStatuses.All);
}
