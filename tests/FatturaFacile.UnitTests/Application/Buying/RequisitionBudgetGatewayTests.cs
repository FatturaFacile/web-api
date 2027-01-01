// <copyright file="RequisitionBudgetGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionBudgetGatewayTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Check_WithoutAnyBudgetNeverReportsAnOverrun()
    {
        var center = Guid.NewGuid();

        var check = await CheckAsync(new() { [center.ToString()] = 100m, [IRequisitionBudgetGateway.Unassigned] = 5m });

        Assert.Equal((false, false, 105m), (check.HasConfiguredBudget, check.IsOverBudget, check.RequestedAmount));
        Assert.All(check.CostCenters!, c => Assert.Equal(BudgetAllocation.None, c.Source));
    }

    [Fact]
    public async Task Check_UsesTheBudgetingVersionAndCountsTheOpenRequisitions()
    {
        var center = Guid.NewGuid();
        var version = new BudgetVersion { FiscalYear = 2026, Status = BudgetVersionStatuses.Approved, Currency = "EUR" };
        _harness.Repository<BudgetVersion>().Items.Add(version);
        _harness.Repository<BudgetLine>().Items.Add(new BudgetLine { VersionId = version.Id, AccountId = Guid.NewGuid(), CostCenterId = center, Period = 1, Amount = 500m });
        var open = _harness.AddRequisition(status: "approved", costCenter: center);
        _ = _harness.AddRequisitionLine(open, quantity: 30m, unitPrice: 10m);

        var check = await CheckAsync(new() { [center.ToString()] = 250m });

        var row = Assert.Single(check.CostCenters!);
        Assert.Equal((BudgetAllocation.Budgeting, 500m, 300m, 200m), (row.Source, row.AllocatedBudget, row.CommittedAmount, row.ResidualAvailable));
        Assert.Equal((true, 50m, -50m), (check.IsOverBudget, check.OverageAmount, check.ProjectedResidual));
    }

    [Fact]
    public async Task Check_FallsBackToTheControllingPlanAndItsAnalyticalActuals()
    {
        var center = Guid.NewGuid();
        var plan = new ControllingBudgetPlan { FiscalYear = 2026, Status = "locked", CurrencyCode = "EUR" };
        _harness.Repository<ControllingBudgetPlan>().Items.Add(plan);
        _harness.Repository<ControllingBudgetLine>().Items.Add(new ControllingBudgetLine { PlanId = plan.Id, CostCenterId = center, NatureType = "cost", AnnualTotal = 1000m });
        _harness.Repository<ControllingLedgerEntry>().Items.Add(new ControllingLedgerEntry { FiscalYear = 2026, CostCenterId = center, NatureType = "cost", Amount = 400m });

        var check = await CheckAsync(new() { [center.ToString()] = 100m });

        var row = Assert.Single(check.CostCenters!);
        Assert.Equal((BudgetAllocation.Controlling, 1000m, 400m, 500m, false), (row.Source, row.AllocatedBudget, row.ActualSpent, row.ProjectedResidual, row.IsOverBudget));
    }

    [Fact]
    public async Task Check_FallsBackToTheApprovedLedgerBudget()
    {
        var center = new CostCenter("CC-1", "Operations");
        _harness.Repository<CostCenter>().Items.Add(center);
        var year = new FiscalYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        _harness.Repository<FiscalYear>().Items.Add(year);
        var budget = new LedgerBudget(year.Id, "Annual", 1);
        budget.Approve(_harness.Now, Guid.NewGuid());
        _harness.Repository<LedgerBudget>().Items.Add(budget);
        _harness.Repository<LedgerBudgetLine>().Items.Add(new LedgerBudgetLine(budget.Id, Guid.NewGuid(), center.Id, 1, 80m));

        var check = await CheckAsync(new() { [center.Id.ToString()] = 100m });

        var row = Assert.Single(check.CostCenters!);
        Assert.Equal((BudgetAllocation.GeneralLedger, "CC-1", "Operations", 20m, true), (row.Source, row.CostCenterCode, row.CostCenterName, row.OverageAmount, row.IsOverBudget));
    }

    private Task<RequisitionBudgetCheck> CheckAsync(Dictionary<string, decimal> amounts) =>
        new RequisitionBudgetGateway(
            _harness.Service<RequisitionBudgetAllocations>(),
            _harness.Service<RequisitionBudgetConsumption>(),
            _harness.Service<ProcurementSettingsService>(),
            _harness.Repository<CostCenter>(),
            _harness.Repository<ControllingCostCenter>(),
            _harness.Service<ExchangeRateResolver>(),
            _harness.Service<FatturaFacile.Application.Abstractions.IDateTimeProvider>())
            .CheckAsync(amounts, "EUR", 2026, excludeRequisitionId: null, CancellationToken.None);
}
