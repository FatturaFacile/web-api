// <copyright file="BudgetActualTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BudgetActualTests
{
    private readonly BudgetActual _actual = new(Guid.NewGuid(), CostCenterId: null, 1, Debit: 30m, Credit: 100m);

    [Fact]
    public void Natural_OfACreditAccountIsCreditLessDebit() =>
        Assert.Equal(70m, _actual.Natural(NormalBalances.Credit));

    [Fact]
    public void Natural_OfADebitAccountIsDebitLessCredit() =>
        Assert.Equal(-70m, _actual.Natural(NormalBalances.Debit));
}
