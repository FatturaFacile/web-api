// <copyright file="VatSettlementPeriodStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatSettlementPeriodStatusesTests
{
    [Fact]
    public void All_ListsTheThreeStatusesInOrder() =>
        Assert.Equal(["DRAFT", "LOCKED", "FILED"], VatSettlementPeriodStatuses.All);
}
