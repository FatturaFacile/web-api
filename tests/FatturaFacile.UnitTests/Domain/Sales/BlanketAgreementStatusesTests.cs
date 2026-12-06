// <copyright file="BlanketAgreementStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BlanketAgreementStatusesTests
{
    [Fact]
    public void All_ListsTheSixStatuses() =>
        Assert.Equal(["draft", "active", "suspended", "exhausted", "expired", "closed"], BlanketAgreementStatuses.All);

    [Theory]
    [InlineData("draft", "active")]
    [InlineData("suspended", "active")]
    [InlineData("active", "suspended")]
    [InlineData("draft", "closed")]
    [InlineData("active", "closed")]
    [InlineData("suspended", "closed")]
    [InlineData("exhausted", "closed")]
    [InlineData("expired", "closed")]
    public void CanMove_AllowsTheDocumentedTransitions(string from, string to) =>
        Assert.True(BlanketAgreementStatuses.CanMove(from, to));

    [Theory]
    [InlineData("active", "active")]
    [InlineData("exhausted", "active")]
    [InlineData("expired", "active")]
    [InlineData("closed", "active")]
    [InlineData("draft", "suspended")]
    [InlineData("suspended", "suspended")]
    [InlineData("exhausted", "suspended")]
    [InlineData("closed", "suspended")]
    [InlineData("closed", "closed")]
    [InlineData("draft", "draft")]
    [InlineData("active", "draft")]
    [InlineData("active", "exhausted")]
    [InlineData("active", "expired")]
    [InlineData("unknown", "active")]
    [InlineData("active", "unknown")]
    public void CanMove_RefusesEveryOtherTransition(string from, string to) =>
        Assert.False(BlanketAgreementStatuses.CanMove(from, to));

    [Fact]
    public void Types_ListTheTwoWaysToConsumeAnAgreement() =>
        Assert.Equal(["quantity_based", "value_based"], BlanketAgreementTypes.All);

    [Fact]
    public void PricingLockModes_ListTheTwoModes() =>
        Assert.Equal(["fixed_contract_price", "spot_price_with_discount"], BlanketPricingLockModes.All);
}
