// <copyright file="IssueDropshipmentDdtCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class IssueDropshipmentDdtCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_NumbersTheDocumentAndMovesTheDropshipmentToDdtIssued()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        var dto = await Issue(dropship.Id, new DropshipTransportInput { Carrier = "DHL", Packages = 2 });

        Assert.StartsWith("PO-2026-", dto.DdtNumber, StringComparison.Ordinal);
        Assert.Equal(("ddt_issued", _harness.Now), (dto.Status, dto.DdtIssuedAt));
        Assert.Equal(dto.DdtNumber, dto.DdtPayload!.Value.GetProperty("number").GetString());
        Assert.Equal("DHL", dto.DdtPayload.Value.GetProperty("transport").GetProperty("carrier").GetString());
        Assert.Equal(order.PoNumber, dto.DdtPayload.Value.GetProperty("origin").GetProperty("purchase_order").GetString());
        Assert.Null(dto.VirtualStockMovements);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WritesTheHeaderOfTheCompany()
    {
        _ = _harness.UseTenantRecord("EUR");
        var (dropship, _, _) = _harness.AddDropshipment();

        var dto = await Issue(dropship.Id);

        Assert.Equal(("Acme SA", "CH"), (dto.DdtPayload!.Value.GetProperty("sender").GetProperty("name").GetString(), dto.DdtPayload.Value.GetProperty("sender").GetProperty("country_code").GetString()));
    }

    [Fact]
    public async Task Handle_JournalsTheDocument()
    {
        var (dropship, _, _) = _harness.AddDropshipment();

        var dto = await Issue(dropship.Id);

        var (_, _, name, payload) = Assert.Single(_harness.Events);
        Assert.Equal("dropship_ddt_issued", name);
        Assert.Equal(dto.DdtNumber, payload!["ddt_number"]);
    }

    [Fact]
    public async Task Handle_ASecondCallReturnsTheSameDocument()
    {
        var (dropship, _, _) = _harness.AddDropshipment();

        var first = await Issue(dropship.Id);
        var second = await Issue(dropship.Id, new DropshipTransportInput { Carrier = "UPS" });

        Assert.Equal(first.DdtNumber, second.DdtNumber);
        Assert.Equal("auto", second.VatSchemeSource);
        Assert.False(second.DdtPayload!.Value.GetProperty("transport").TryGetProperty("carrier", out _));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _ = Assert.Single(_harness.Events);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public async Task Handle_IsAllowedWhileTheSupplierHoldsTheOrder(string status)
    {
        var (dropship, _, _) = _harness.AddDropshipment(status);

        var dto = await Issue(dropship.Id);

        Assert.Equal("ddt_issued", dto.Status);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    [InlineData(PurchaseOrderStatus.Received)]
    public async Task Handle_IsForbiddenWhenTheOrderIsNotWithTheSupplier(string status)
    {
        var (dropship, _, _) = _harness.AddDropshipment(status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Issue(dropship.Id));

        Assert.Equal("purchase_order_not_dispatchable", error.Code);
        Assert.Null(dropship.DdtNumber);
        Assert.Equal(DropshipStatuses.Pending, dropship.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AnUnknownDropshipmentIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Issue(Guid.NewGuid()));

        Assert.Equal(DropshipmentErrors.DropshipmentNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<IssueDropshipmentDdtCommand, DropshipmentDto>().Handle(null!, CancellationToken.None));

    private Task<DropshipmentDto> Issue(Guid id, DropshipTransportInput? transport = null) =>
        _harness.Send(new IssueDropshipmentDdtCommand(id, transport ?? new DropshipTransportInput()));
}
