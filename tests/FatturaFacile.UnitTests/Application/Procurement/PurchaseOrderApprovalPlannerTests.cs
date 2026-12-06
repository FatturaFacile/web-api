// <copyright file="PurchaseOrderApprovalPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderApprovalPlannerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequiresApproval_IsFalseWithoutAnyMatrix() =>
        Assert.False(await Requires(Order(500m)));

    [Fact]
    public async Task RequiresApproval_IsTrueWhenATierCoversTheAmount()
    {
        _ = _harness.AddMatrix("A", levels: [1]);

        Assert.True(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_IsFalseWhenNoTierReachesTheAmount()
    {
        _ = _harness.AddMatrix("A", levels: [1]);

        Assert.False(await Requires(Order(50m)));
    }

    [Theory]
    [InlineData(500, false)]
    [InlineData(300, true)]
    [InlineData(50, true)]
    public async Task RequiresApproval_TheMaximumThresholdIsInclusive(int total, bool expected)
    {
        _ = _harness.AddMatrix("A", levels: [1]);
        Tier().SetThresholds(null, 300m, "EUR");

        Assert.Equal(expected, await Requires(Order(total)));
    }

    [Theory]
    [InlineData(100, true, true)]
    [InlineData(100, false, false)]
    [InlineData(101, false, true)]
    public async Task RequiresApproval_TheMinimumThresholdFollowsItsInclusiveFlag(int total, bool inclusive, bool expected)
    {
        _ = _harness.AddMatrix("A", levels: [1]);
        ProcurementHarness.SetProperty(Tier(), nameof(ApprovalMatrixTier.ThresholdMinInclusive), inclusive);

        Assert.Equal(expected, await Requires(Order(total)));
    }

    [Fact]
    public async Task RequiresApproval_IgnoresInactiveMatricesAndOtherTargets()
    {
        _ = _harness.AddMatrix("Inactive", active: false, levels: [1]);
        _ = _harness.AddMatrix("Invoice", ApprovalMatrixTargets.PassiveInvoice, levels: [1]);

        Assert.False(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_ACostCenterMatrixAppliesOnlyToTheOrdersOfThatCostCenter()
    {
        var center = Guid.NewGuid();
        _ = _harness.AddMatrix("A", costCenter: center, levels: [1]);

        Assert.True(await Requires(Order(500m, center)));
        Assert.False(await Requires(Order(500m, Guid.NewGuid())));
        Assert.False(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_AMatrixWithoutCostCenterAppliesToEveryOrder()
    {
        _ = _harness.AddMatrix("A", levels: [1]);

        Assert.True(await Requires(Order(500m, Guid.NewGuid())));
    }

    [Fact]
    public async Task RequiresApproval_TheMatrixOfLowestPriorityDecidesFirst()
    {
        var strict = _harness.AddMatrix("Strict", levels: [10]);
        ProcurementHarness.SetProperty(strict, nameof(ApprovalMatrix.Priority), 1);
        ProcurementHarness.SetProperty(strict, nameof(ApprovalMatrix.AutoApproveBelow), 600m);
        var loose = _harness.AddMatrix("Loose", levels: [1]);
        ProcurementHarness.SetProperty(loose, nameof(ApprovalMatrix.Priority), 5);
        var order = Order(500m);

        Assert.False(await Requires(order));

        ProcurementHarness.SetProperty(strict, nameof(ApprovalMatrix.Priority), 9);
        Assert.True(await Requires(order));
    }

    [Fact]
    public async Task RequiresApproval_AtTheSamePriorityTheCostCenterMatrixComesFirst()
    {
        var center = Guid.NewGuid();
        _ = _harness.AddMatrix("A-global", levels: [1]);
        var scoped = _harness.AddMatrix("B-center", costCenter: center, levels: [10]);
        ProcurementHarness.SetProperty(scoped, nameof(ApprovalMatrix.AutoApproveBelow), 1000m);

        Assert.False(await Requires(Order(500m, center)));
    }

    [Fact]
    public async Task RequiresApproval_AutoApprovalOfAnotherCostCenterDoesNotApply()
    {
        var scoped = _harness.AddMatrix("A-center", costCenter: Guid.NewGuid(), levels: [10]);
        ProcurementHarness.SetProperty(scoped, nameof(ApprovalMatrix.AutoApproveBelow), 1000m);
        _ = _harness.AddMatrix("B-global", levels: [1]);

        Assert.True(await Requires(Order(500m, Guid.NewGuid())));
    }

    [Fact]
    public async Task RequiresApproval_ADefaultMatrixCoversTheAmountWhenNoOrdinaryOneDoes()
    {
        var fallback = _harness.AddMatrix("Default", levels: [1]);
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.IsDefault), true);

        Assert.True(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_ADefaultMatrixCanAutoApproveBeforeTheFallbackApprover()
    {
        var ordinary = _harness.AddMatrix("Ordinary", levels: [10]);
        ProcurementHarness.SetProperty(ordinary, nameof(ApprovalMatrix.FallbackApproverType), ApproverTypes.Role);
        ProcurementHarness.SetProperty(ordinary, nameof(ApprovalMatrix.FallbackApproverValue), "admin");
        var fallback = _harness.AddMatrix("Default");
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.IsDefault), true);
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.AutoApproveBelow), 1000m);

        Assert.False(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_ADefaultMatrixThatNeitherCoversNorAutoApprovesFallsThrough()
    {
        var fallback = _harness.AddMatrix("Default", levels: [10]);
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.IsDefault), true);

        Assert.False(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_AFallbackApproverRequiresApprovalWhenNothingElseDecides()
    {
        var matrix = _harness.AddMatrix("A", levels: [10]);
        ProcurementHarness.SetProperty(matrix, nameof(ApprovalMatrix.FallbackApproverType), ApproverTypes.Role);
        ProcurementHarness.SetProperty(matrix, nameof(ApprovalMatrix.FallbackApproverValue), "admin");

        Assert.True(await Requires(Order(500m)));
    }

    [Theory]
    [InlineData(null, "admin")]
    [InlineData("role", null)]
    [InlineData("role", "  ")]
    public async Task RequiresApproval_AnIncompleteFallbackApproverIsIgnored(string? type, string? value)
    {
        var matrix = _harness.AddMatrix("A", levels: [10]);
        ProcurementHarness.SetProperty(matrix, nameof(ApprovalMatrix.FallbackApproverType), type);
        ProcurementHarness.SetProperty(matrix, nameof(ApprovalMatrix.FallbackApproverValue), value);

        Assert.False(await Requires(Order(500m)));
    }

    [Fact]
    public async Task RequiresApproval_RejectsANullOrder() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<PurchaseOrderApprovalPlanner>().RequiresApprovalAsync(order: null!, CancellationToken.None));

    private Task<bool> Requires(PurchaseOrder order) =>
        _harness.Service<PurchaseOrderApprovalPlanner>().RequiresApprovalAsync(order, CancellationToken.None);

    private ApprovalMatrixTier Tier() => _harness.Repository<ApprovalMatrixTier>().Items.Single();

    private PurchaseOrder Order(decimal total, Guid? costCenter = null)
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.SetTotals(total, 0m, total);
        order.SetDimensions(branchId: null, departmentId: null, costCenter, projectId: null);
        return order;
    }
}
