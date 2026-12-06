// <copyright file="GetDropshipmentQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetDropshipmentQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheDropshipmentWithAnEmptyListOfMovements()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        var dto = await _harness.Send(new GetDropshipmentQuery(dropship.Id));

        Assert.Equal((dropship.Id, order.Id), (dto.Id, dto.PurchaseOrderId));
        Assert.Empty(dto.VirtualStockMovements!);
    }

    [Fact]
    public async Task Handle_ReturnsTheMovementsOfTheDeliveries()
    {
        var (dropship, _, _) = _harness.AddDropshipment();
        _ = await _harness.Send(new RecordDropshipmentDeliveryCommand(dropship.Id, new DropshipDeliveryInput()));

        var dto = await _harness.Send(new GetDropshipmentQuery(dropship.Id));

        Assert.Equal(2, dto.VirtualStockMovements!.Count);
    }

    [Fact]
    public async Task Handle_AnUnknownDropshipmentIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetDropshipmentQuery(Guid.NewGuid())));

        Assert.Equal(DropshipmentErrors.DropshipmentNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetDropshipmentQuery, DropshipmentDto>().Handle(null!, CancellationToken.None));
}
