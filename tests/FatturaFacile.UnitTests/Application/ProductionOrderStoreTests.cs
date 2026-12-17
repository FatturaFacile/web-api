// <copyright file="ProductionOrderStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The lifecycle of production orders.</summary>
public sealed class ProductionOrderStoreTests
{
    private static readonly DateTime Now = new(2026, 3, 2, 8, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IRepository<ManufacturingProductionOrder>> _orders = new();

    [Theory]
    [InlineData("planned", "released")]
    [InlineData("planned", "cancelled")]
    [InlineData("released", "in_progress")]
    [InlineData("released", "completed")]
    [InlineData("in_progress", "completed")]
    [InlineData("completed", "closed")]
    public void Transition_AllowsTheLifecycle(string from, string to)
    {
        var order = new ManufacturingProductionOrder { Status = from };

        Store().Transition(order, to);

        Assert.Equal(to, order.Status);
    }

    [Theory]
    [InlineData("planned", "closed")]
    [InlineData("in_progress", "released")]
    [InlineData("closed", "cancelled")]
    [InlineData("cancelled", "released")]
    public void Transition_RefusesOtherMoves(string from, string to)
    {
        var order = new ManufacturingProductionOrder { Status = from };

        var error = Assert.Throws<FieldRuleViolationException>(() => Store().Transition(order, to));

        Assert.Equal("mfg_order_status", error.Code);
    }

    [Fact]
    public void Touch_StartsAReleasedOrderOnce_AndSaveAdvancesTheVersion()
    {
        var store = Store();
        var order = new ManufacturingProductionOrder { Status = ManufacturingProductionOrder.Released };

        store.Touch(order);
        store.Touch(order);
        store.Save(order);

        Assert.Equal((ManufacturingProductionOrder.InProgress, (DateTime?)Now, 1), (order.Status, order.ActualStartDate, order.LockVersion));
        _orders.Verify(r => r.Update(order), Times.Once);
    }

    [Fact]
    public async Task RequireOpen_RefusesAMissingOrAPlannedOrder()
    {
        var order = new ManufacturingProductionOrder();
        _ = _orders.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Store().RequireOpenAsync(order.Id, CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Store().RequireAsync(Guid.NewGuid(), CancellationToken.None));
    }

    private ProductionOrderStore Store()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.Setup(c => c.UtcNow).Returns(Now);
        return new ProductionOrderStore(_orders.Object, clock.Object);
    }
}
