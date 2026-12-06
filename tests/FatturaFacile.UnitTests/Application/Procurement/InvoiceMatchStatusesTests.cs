// <copyright file="InvoiceMatchStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchStatusesTests
{
    [Theory]
    [InlineData(InvoiceMatchStatuses.BlockedDiscrepancy, true)]
    [InlineData(InvoiceMatchStatuses.PendingCreditNote, true)]
    [InlineData(InvoiceMatchStatuses.Matched, false)]
    [InlineData(InvoiceMatchStatuses.WithinTolerance, false)]
    [InlineData(InvoiceMatchStatuses.OverrideApproved, false)]
    [InlineData(InvoiceMatchStatuses.Resolved, false)]
    [InlineData(null, false)]
    public void IsBlocking_IsTrueOnlyForTheStatusesThatHoldTheInvoice(string? status, bool expected) =>
        Assert.Equal(expected, InvoiceMatchStatuses.IsBlocking(status));

    [Fact]
    public void All_ListsEveryStatus() => Assert.Contains(InvoiceMatchStatuses.Matched, InvoiceMatchStatuses.All);

    [Fact]
    public void Types_ListTheTwoMatchTypes()
    {
        Assert.Contains(InvoiceMatchTypes.TwoWay, InvoiceMatchTypes.All);
        Assert.Contains(InvoiceMatchTypes.ThreeWay, InvoiceMatchTypes.All);
    }

    [Theory]
    [InlineData(ToleranceScopes.Tenant, 0)]
    public void Specificity_OfTheTenantScopeIsTheLowest(string scope, int expected) => Assert.Equal(expected, ToleranceScopes.Specificity(scope) - ToleranceScopes.Specificity(ToleranceScopes.Tenant));

    [Fact]
    public void Specificity_RanksTheScopes()
    {
        Assert.True(ToleranceScopes.Specificity(ToleranceScopes.Supplier) > ToleranceScopes.Specificity(ToleranceScopes.Tenant));
        Assert.True(ToleranceScopes.Specificity(ToleranceScopes.Rule) >= ToleranceScopes.Specificity(ToleranceScopes.Supplier));
        Assert.True(ToleranceScopes.UsesSupplier(ToleranceScopes.Rule));
        Assert.True(ToleranceScopes.UsesCategory(ToleranceScopes.ItemCategory));
        Assert.False(ToleranceScopes.UsesSupplier(ToleranceScopes.Tenant));
    }
}
