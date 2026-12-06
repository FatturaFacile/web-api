// <copyright file="ApprovalMatrixTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class ApprovalMatrixTests
{
    [Fact]
    public void New_TrimsTheTextsAndAppliesTheDefaults()
    {
        var matrix = new ApprovalMatrix(" CODE-1 ", " Orders ", @"Modules\Procurement\Models\PurchaseOrder");

        Assert.Equal(("CODE-1", "Orders", @"Modules\Procurement\Models\PurchaseOrder"), (matrix.Code, matrix.Name, matrix.TargetEntityType));
        Assert.Equal((true, 100, false), (matrix.IsActive, matrix.Priority, matrix.IsDefault));
        Assert.Null(matrix.Currency);
        Assert.Null(matrix.AutoApproveBelow);
        Assert.Null(matrix.FallbackApproverType);
        Assert.Null(matrix.FallbackApproverValue);
    }

    [Fact]
    public void New_RejectsEmptyOrLongTexts()
    {
        Assert.Throws<ArgumentException>(() => new ApprovalMatrix(" ", "Orders", "T"));
        Assert.Throws<ArgumentException>(() => new ApprovalMatrix("C", string.Empty, "T"));
        Assert.Throws<ArgumentException>(() => new ApprovalMatrix("C", "Orders", " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ApprovalMatrix("C", new string('n', 256), "T"));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var matrix = new ApprovalMatrix("C", "Orders", "T");
        var tenant = Guid.NewGuid();

        matrix.AssignTenant(tenant);

        Assert.Equal(tenant, matrix.TenantId);
    }

    [Fact]
    public void Deactivate_TakesTheMatrixOutOfForce()
    {
        var matrix = new ApprovalMatrix("C", "Orders", "T");

        matrix.Deactivate();

        Assert.False(matrix.IsActive);
    }
}
