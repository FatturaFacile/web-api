// <copyright file="RequisitionApprovalPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionApprovalPlannerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1500, 2)]
    [InlineData(20000, 3)]
    public async Task Plan_WithoutAnyMatrix_UsesTheDefaultTiersOfTheAmount(double amount, int tiers)
    {
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(Math.Round((decimal)amount, 8, MidpointRounding.ToEven)));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal(tiers, plan.Count);
        Assert.Equal("department_manager", plan[0].ApproverValue);
    }

    [Fact]
    public async Task Plan_TakesTheTiersOfTheMatrixThatCoverTheAmount()
    {
        _ = _harness.AddMatrix("Requisitions", ApprovalMatrixTargets.PurchaseRequisition, levels: [1, 2, 3]);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(250m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal([1, 2], plan.Select(t => t.Level));
        Assert.All(plan, tier => Assert.Equal((ApproverTypes.Role, "admin", "Admin", null), (tier.ApproverType, tier.ApproverValue, tier.Label, tier.ThresholdMin)));
    }

    [Fact]
    public async Task Plan_AmountsNoTierCoversNeedNoApproval()
    {
        _ = _harness.AddMatrix("Requisitions", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(50m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Empty(plan);
    }

    [Fact]
    public async Task Plan_AMatrixThatApprovesTheAmountByItselfStopsTheSearch()
    {
        var generic = _harness.AddMatrix("Generic", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        var limited = _harness.AddMatrix("Limited", ApprovalMatrixTargets.PurchaseRequisition, levels: [5]);
        ProcurementHarness.SetProperty(limited, nameof(ApprovalMatrix.AutoApproveBelow), 100m);
        ProcurementHarness.SetProperty(limited, nameof(ApprovalMatrix.Priority), 1);
        ProcurementHarness.SetProperty(generic, nameof(ApprovalMatrix.Priority), 2);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(60m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Empty(plan);
    }

    [Fact]
    public async Task Plan_ALimitedMatrixOfAnotherCostCenterDoesNotApproveTheAmount()
    {
        var limited = _harness.AddMatrix("Limited", ApprovalMatrixTargets.PurchaseRequisition, Guid.NewGuid(), levels: [5]);
        ProcurementHarness.SetProperty(limited, nameof(ApprovalMatrix.AutoApproveBelow), 100m);
        _ = _harness.AddMatrix("Generic", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(150m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal([1], plan.Select(t => t.Level));
    }

    [Fact]
    public async Task Plan_AMatrixOfTheCostCenterWinsOverAGenericOneOfTheSamePriority()
    {
        var center = Guid.NewGuid();
        _ = _harness.AddMatrix("Generic", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        _ = _harness.AddMatrix("Center", ApprovalMatrixTargets.PurchaseRequisition, center, levels: [1, 2]);
        var requisition = _harness.AddRequisition(costCenter: center, configure: r => r.SetTotal(500m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal([1, 2], plan.Select(t => t.Level));
    }

    [Fact]
    public async Task Plan_AMatrixOfAnotherCostCenterIsIgnored()
    {
        _ = _harness.AddMatrix("Other", ApprovalMatrixTargets.PurchaseRequisition, Guid.NewGuid(), levels: [1]);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(500m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Empty(plan);
    }

    [Fact]
    public async Task Plan_TheLowestPriorityNumberIsTriedFirst()
    {
        var late = _harness.AddMatrix("Late", ApprovalMatrixTargets.PurchaseRequisition, levels: [1, 2]);
        var early = _harness.AddMatrix("Early", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        ProcurementHarness.SetProperty(late, nameof(ApprovalMatrix.Priority), 200);
        ProcurementHarness.SetProperty(early, nameof(ApprovalMatrix.Priority), 10);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(500m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal([1], plan.Select(t => t.Level));
    }

    [Fact]
    public async Task Plan_TheDefaultMatrixIsUsedWhenNoOrdinaryMatrixGivesATier()
    {
        _ = _harness.AddMatrix("Other", ApprovalMatrixTargets.PurchaseRequisition, Guid.NewGuid(), levels: [1]);
        var fallback = _harness.AddMatrix("Default", ApprovalMatrixTargets.PurchaseRequisition, levels: [1, 2]);
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.IsDefault), true);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(300m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal([1, 2], plan.Select(t => t.Level));
    }

    [Fact]
    public async Task Plan_TheDefaultMatrixCanApproveByItself()
    {
        var fallback = _harness.AddMatrix("Default", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.IsDefault), true);
        ProcurementHarness.SetProperty(fallback, nameof(ApprovalMatrix.AutoApproveBelow), 100m);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(10m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Empty(plan);
    }

    [Fact]
    public async Task Plan_TheFallbackApproverComesLast()
    {
        var matrix = _harness.AddMatrix("Fallback", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        ProcurementHarness.SetProperty(matrix, nameof(ApprovalMatrix.FallbackApproverType), ApproverTypes.Role);
        ProcurementHarness.SetProperty(matrix, nameof(ApprovalMatrix.FallbackApproverValue), "department_manager");
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(20m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        var tier = Assert.Single(plan);
        Assert.Equal((1, ApproverTypes.Role, "department_manager", "Department manager"), (tier.Level, tier.ApproverType, tier.ApproverValue, tier.Label));
    }

    [Fact]
    public async Task Plan_InactiveMatricesAndMatricesOfOtherDocumentsAreIgnored()
    {
        _ = _harness.AddMatrix("Off", ApprovalMatrixTargets.PurchaseRequisition, active: false, levels: [1]);
        _ = _harness.AddMatrix("Orders", ApprovalMatrixTargets.PurchaseOrder, levels: [1]);
        var requisition = _harness.AddRequisition(configure: r => r.SetTotal(5000m));

        var plan = await Planner().PlanAsync(requisition, CancellationToken.None);

        Assert.Equal(2, plan.Count);
        Assert.Equal("department_manager", plan[0].ApproverValue);
    }

    [Fact]
    public async Task Plan_NullRequisition_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Planner().PlanAsync(null!, CancellationToken.None));

    private RequisitionApprovalPlanner Planner() => _harness.Service<RequisitionApprovalPlanner>();
}
