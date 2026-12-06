// <copyright file="GetRfqQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetRfqQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheRfqWithItsLinesAndSuppliers()
    {
        var supplier = _harness.AddOrderableSupplier("SUP-1");
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        var rfq = await _harness.Send(new GetRfqQuery(draft.Id));

        Assert.Equal(draft.Id, rfq.Id);
        Assert.Equal("Laptop", Assert.Single(rfq.Lines!).Description);
        Assert.Equal("Acme SUP-1", Assert.Single(rfq.Suppliers!).SupplierName);
        Assert.Empty(rfq.Attachments!);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetRfqQuery(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<GetRfqQuery, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
