// <copyright file="AccountMovementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountMovementTests
{
    [Theory]
    [InlineData(100, 40, 60)]
    [InlineData(40, 100, -60)]
    [InlineData(0, 0, 0)]
    public void Net_IsDebitLessCredit(int debit, int credit, int expected) =>
        Assert.Equal(expected, new AccountMovement(Guid.NewGuid(), "1100", "Cash", "asset", debit, credit).Net);
}
