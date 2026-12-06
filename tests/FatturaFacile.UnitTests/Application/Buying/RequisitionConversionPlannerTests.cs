// <copyright file="RequisitionConversionPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionConversionPlannerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Plan_PreparesTheLinesInTheOrderOfTheRequestWithTheirDimensions()
    {
        var (headerCenter, lineCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var first = Approved(costCenter: headerCenter);
        var second = Approved();
        var catalog = Guid.NewGuid();
        var chairs = _harness.AddRequisitionLine(first, "Chairs", 10m, 5m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.CatalogItem, catalog, null, null, "BOX", 5m, 50m, null, project)));
        var desks = _harness.AddRequisitionLine(second, "Desks", 3m, 100m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, null, null, null, "PCS", 100m, 300m, lineCenter, null)));

        var plan = await Planner().PlanAsync([new ConversionItem(desks.Id, 2m), new ConversionItem(chairs.Id, 4m)], CancellationToken.None);

        Assert.Equal([desks.Id, chairs.Id], plan.Prepared.Select(p => p.RequisitionLineId));
        var (prepared, preparedChairs) = (plan.Prepared[0], plan.Prepared[1]);
        Assert.Equal((second.Id, second.RequisitionNumber, "Desks", 2m, "PCS", 100m, lineCenter, null), (prepared.RequisitionId, prepared.RequisitionNumber, prepared.Description, prepared.Quantity, prepared.UnitOfMeasure, prepared.EstimatedUnitPrice, prepared.CostCenterId, prepared.ProjectId));
        Assert.Equal((catalog, "BOX", headerCenter, project, first.RequestedDeliveryDate), (preparedChairs.CatalogItemId, preparedChairs.UnitOfMeasure, preparedChairs.CostCenterId, preparedChairs.ProjectId, preparedChairs.RequestedDeliveryDate));
        Assert.Equal([chairs.Id], preparedChairs.SourceLineIds);
        Assert.Equal(2, plan.Requisitions.Count);
        Assert.Equal((2m, 4m, "EUR"), (plan.QuantityByLine[desks.Id], plan.QuantityByLine[chairs.Id], plan.Currency));
        Assert.Same(chairs, plan.Lines[chairs.Id]);
    }

    [Fact]
    public async Task Plan_ALineRequestedSeveralTimesIsSummed()
    {
        var line = _harness.AddRequisitionLine(Approved(), "Chairs", 10m, 5m);

        var plan = await Planner().PlanAsync([new ConversionItem(line.Id, 4m), new ConversionItem(line.Id, 5m)], CancellationToken.None);

        Assert.Equal(9m, plan.QuantityByLine[line.Id]);
        Assert.Equal(2, plan.Prepared.Count);
        Assert.Single(plan.Requisitions);
    }

    [Fact]
    public async Task Plan_TheSummedQuantityCannotExceedWhatIsLeft()
    {
        var line = _harness.AddRequisitionLine(Approved(), "Chairs", 10m, 5m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(line.Id, 4m), new ConversionItem(line.Id, 7m)], CancellationToken.None));

        Assert.Equal(["items.1.quantity"], error.Errors.Keys);
    }

    [Fact]
    public async Task Plan_TheQuantityAlreadyConvertedIsNotAvailableAgain()
    {
        var line = _harness.AddRequisitionLine(Approved(RequisitionStatuses.PartiallyConverted), "Chairs", 10m, 5m);
        line.AddConverted(6m, ordered: true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(line.Id, 5m)], CancellationToken.None));
        var plan = await Planner().PlanAsync([new ConversionItem(line.Id, 4m)], CancellationToken.None);

        Assert.Equal(["items.0.quantity"], error.Errors.Keys);
        Assert.Equal(4m, plan.QuantityByLine[line.Id]);
    }

    [Theory]
    [InlineData(RequisitionStatuses.Draft)]
    [InlineData(RequisitionStatuses.PendingApproval)]
    [InlineData(RequisitionStatuses.Rejected)]
    [InlineData(RequisitionStatuses.Converted)]
    [InlineData(RequisitionStatuses.Cancelled)]
    public async Task Plan_ARequisitionThatIsNotConvertibleIsRefused(string status)
    {
        var line = _harness.AddRequisitionLine(Approved(status), "Chairs", 10m, 5m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(line.Id, 1m)], CancellationToken.None));

        Assert.Equal(["items.0.requisition_line_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Plan_AnUnknownLineIsRefused()
    {
        var known = _harness.AddRequisitionLine(Approved(), "Chairs", 10m, 5m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(known.Id, 1m), new ConversionItem(Guid.NewGuid(), 1m)], CancellationToken.None));

        Assert.Equal(["items"], error.Errors.Keys);
    }

    [Fact]
    public async Task Plan_ALineWhoseRequisitionIsMissingIsRefused()
    {
        var orphan = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Orphan", 1m);
        _harness.Repository<PurchaseRequisitionLine>().Items.Add(orphan);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(orphan.Id, 1m)], CancellationToken.None));

        Assert.Equal(["items"], error.Errors.Keys);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task Plan_TheQuantityMustBePositive(int? quantity)
    {
        var line = _harness.AddRequisitionLine(Approved(), "Chairs", 10m, 5m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(line.Id, quantity)], CancellationToken.None));

        Assert.Equal(["items.0.quantity"], error.Errors.Keys);
    }

    [Fact]
    public async Task Plan_TheQuantityIsRoundedToFourDecimals()
    {
        var line = _harness.AddRequisitionLine(Approved(), "Chairs", 10m, 5m);

        var plan = await Planner().PlanAsync([new ConversionItem(line.Id, 1.23456m)], CancellationToken.None);

        Assert.Equal(1.2346m, plan.Prepared[0].Quantity);
    }

    [Fact]
    public async Task Plan_RequisitionsInDifferentCurrenciesCannotBeConvertedTogether()
    {
        var euro = _harness.AddRequisitionLine(Approved(currency: "EUR"), "A", 1m, 1m);
        var franc = _harness.AddRequisitionLine(Approved(currency: "CHF"), "B", 1m, 1m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Planner().PlanAsync([new ConversionItem(euro.Id, 1m), new ConversionItem(franc.Id, 1m)], CancellationToken.None));
        var chf = await Planner().PlanAsync([new ConversionItem(franc.Id, 1m)], CancellationToken.None);

        Assert.Equal(["items"], error.Errors.Keys);
        Assert.Equal("CHF", chf.Currency);
    }

    [Fact]
    public async Task Plan_NullItems_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Planner().PlanAsync(null!, CancellationToken.None));

    private PurchaseRequisition Approved(string status = RequisitionStatuses.Approved, string currency = "EUR", Guid? costCenter = null) =>
        _harness.AddRequisition(status: status, currency: currency, costCenter: costCenter);

    private RequisitionConversionPlanner Planner() => _harness.Service<RequisitionConversionPlanner>();
}
