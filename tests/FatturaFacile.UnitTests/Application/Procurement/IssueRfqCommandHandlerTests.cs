// <copyright file="IssueRfqCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class IssueRfqCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_IssuesADraftWithTodaysDate()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        var rfq = await _harness.Send(new IssueRfqCommand(draft.Id));

        Assert.Equal(RfqStatuses.Issued, rfq.Status);
        Assert.Equal(ProcurementHarness.DefaultToday, rfq.IssueDate);
    }

    [Fact]
    public async Task Handle_RejectsAnRfqThatIsNotADraft()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _ = await _harness.Send(new IssueRfqCommand(draft.Id));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new IssueRfqCommand(draft.Id)));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new IssueRfqCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<IssueRfqCommand, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
