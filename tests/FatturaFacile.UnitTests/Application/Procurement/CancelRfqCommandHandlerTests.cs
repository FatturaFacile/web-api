// <copyright file="CancelRfqCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CancelRfqCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CancelsADraftAndRecordsTheReason()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        var rfq = await _harness.Send(new CancelRfqCommand(draft.Id, "Budget frozen"));

        Assert.Equal(RfqStatuses.Cancelled, rfq.Status);
        var (_, _, _, payload) = _harness.Events.Last(e => string.Equals(e.Name, "cancelled", StringComparison.Ordinal));
        Assert.Equal("Budget frozen", payload!["reason"]);
        Assert.Equal(RfqStatuses.Draft, payload["previous_status"]);
    }

    [Fact]
    public async Task Handle_CancelsAPublishedRfq()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _ = await _harness.Send(new PublishRfqCommand(draft.Id));

        var rfq = await _harness.Send(new CancelRfqCommand(draft.Id, null));

        Assert.Equal(RfqStatuses.Cancelled, rfq.Status);
    }

    [Fact]
    public async Task Handle_RejectsAnRfqThatIsAlreadyCancelled()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _ = await _harness.Send(new CancelRfqCommand(draft.Id, null));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CancelRfqCommand(draft.Id, null)));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAnAwardedRfq()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _harness.Repository<Rfq>().Items.Single().Award("full", _harness.Now, null, null, null, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CancelRfqCommand(draft.Id, null)));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CancelRfqCommand(Guid.NewGuid(), null)));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<CancelRfqCommand, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
