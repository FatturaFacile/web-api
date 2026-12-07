// <copyright file="BudgetStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class BudgetStatusesTests
{
    [Fact]
    public void All_ListsDraftAndApproved() =>
        Assert.Equal(["draft", "approved"], BudgetStatuses.All);

    [Theory]
    [InlineData("draft", true)]
    [InlineData("approved", true)]
    [InlineData("closed", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_AcceptsOnlyTheTwoStatuses(string? value, bool expected) =>
        Assert.Equal(expected, BudgetStatuses.IsValid(value));
}
