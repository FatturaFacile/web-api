// <copyright file="ApprovalMatrixTargetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class ApprovalMatrixTargetsTests
{
    [Theory]
    [InlineData("purchase_order", @"Modules\Procurement\Models\PurchaseOrder")]
    [InlineData("purchase_requisition", @"Modules\Procurement\Models\PurchaseRequisition")]
    [InlineData("passive_invoice", @"App\Models\PassiveInvoice")]
    public void StoredType_MapsAnAliasToTheLaravelClass(string alias, string stored)
    {
        Assert.Equal(stored, ApprovalMatrixTargets.StoredType(alias));
        Assert.Equal(alias, ApprovalMatrixTargets.AliasOf(stored));
    }

    [Fact]
    public void StoredType_RejectsAnUnknownAlias()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ApprovalMatrixTargets.StoredType("quote"));
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixTargets.StoredType(null!));
    }

    [Fact]
    public void AliasOf_ReturnsNullForAnUnknownOrMissingClass()
    {
        Assert.Null(ApprovalMatrixTargets.AliasOf(@"App\Models\Quote"));
        Assert.Null(ApprovalMatrixTargets.AliasOf(null));
    }

    [Theory]
    [InlineData("purchase_order", true)]
    [InlineData("purchase_requisition", true)]
    [InlineData("passive_invoice", false)]
    [InlineData("PURCHASE_ORDER", false)]
    [InlineData(null, false)]
    public void IsProcurementTarget_AcceptsOrdersAndRequisitionsOnly(string? alias, bool expected) =>
        Assert.Equal(expected, ApprovalMatrixTargets.IsProcurementTarget(alias));

    [Fact]
    public void ProcurementAliases_ListsTheTwoProcurementDocuments() =>
        Assert.Equal(["purchase_order", "purchase_requisition"], ApprovalMatrixTargets.ProcurementAliases);
}
