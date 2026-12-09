// <copyright file="ApproveSalesOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class ApproveSalesOrderCommandHandlerTests
{
    private readonly SalesOrderHarness _sales = new();

    [Fact]
    public async Task Handle_ApprovesTheOrderForAManagerAndStoresTheApprover()
    {
        var kit = ManagerKit.Manager();
        var order = _sales.AddOrder(status: SalesOrderStatus.Confirmed);

        var dto = await CreateHandler(kit).Handle(new ApproveSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(SalesOrderStatus.Approved, order.Status);
        Assert.Equal((kit.UserId, SalesFixtures.Now), (order.ApprovedBy, order.ApprovedAt));
        Assert.Equal(SalesOrderStatus.Approved, dto.Status);
        _sales.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.SalesOrderApproved, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesOrder, order.Id, "approved", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesANonManagerAnOrderThatCannotBeApprovedAnUnknownOrderAndANullRequest()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        var cancelled = _sales.AddOrder("SO-2", SalesOrderStatus.Cancelled);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler(ManagerKit.Viewer()).Handle(new ApproveSalesOrderCommand(order.Id), CancellationToken.None));
        var handler = CreateHandler(ManagerKit.Manager());
        var invalid = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ApproveSalesOrderCommand(cancelled.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ApproveSalesOrderCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.True(invalid.Errors.ContainsKey("status"));
        Assert.Equal(SalesOrderStatus.Confirmed, order.Status);
    }

    private ApproveSalesOrderCommandHandler CreateHandler(ManagerKit kit)
    {
        var user = new Mock<ICurrentUserService>();
        user.SetupGet(u => u.UserId).Returns(kit.UserId);
        return new(_sales.Orders, kit.Guard, _sales.Events.Object, user.Object, _sales.Clock.Object, _sales.Assembler, _sales.UnitOfWork.Object, _sales.Academy.Object);
    }
}
