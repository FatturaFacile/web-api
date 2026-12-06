// <copyright file="CreateBillingPlanCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class CreateBillingPlanCommandHandlerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_BuildsSavesAndReturnsThePlanWithItsItems()
    {
        var order = _harness.AddBillableOrder();
        var command = new CreateBillingPlanCommand
        {
            SalesOrderId = new Optional<Guid?>(order.Id),
            Items = new Optional<IReadOnlyList<BillingPlanItemInput>?>([Percent("Advance", 30m, Day(1)), Fixed("Balance", 700m, Day(30))]),
        };

        var dto = await _harness.CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("BP-2026-0001", order.Id, BillingPlanStatuses.Active, 1000m), (dto.ScheduleNumber, dto.SalesOrderId, dto.Status, dto.TotalAmount));
        Assert.Equal(["Advance", "Balance"], dto.Items.Select(i => i.Name));
        Assert.Equal([300m, 700m], dto.Items.Select(i => i.Amount));
        Assert.Equal(30m, dto.Items[0].Percentage);
        Assert.Null(dto.Items[1].Percentage);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ABuilderFailure_SavesNothing()
    {
        var order = _harness.AddBillableOrder(SalesOrderStatus.Cancelled);
        var command = new CreateBillingPlanCommand
        {
            SalesOrderId = new Optional<Guid?>(order.Id),
            Items = new Optional<IReadOnlyList<BillingPlanItemInput>?>([Percent("Advance", 30m, Day(1))]),
        };

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.CreateHandler().Handle(command, CancellationToken.None));

        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
