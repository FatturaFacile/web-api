// <copyright file="ExtendRfqDeadlineCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ExtendRfqDeadlineCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_MovesTheDeadlineOfADraftLater()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        var later = _harness.Now.AddDays(20);

        var rfq = await _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, later));

        Assert.Equal(later, rfq.SubmissionDeadline);
    }

    [Fact]
    public async Task Handle_ExtendsTheLinkOfAPublishedInvitation()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _ = await _harness.Send(new PublishRfqCommand(draft.Id));
        var later = _harness.Now.AddDays(20);

        _ = await _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, later));

        Assert.Equal(later, _harness.Repository<RfqInvitation>().Items.Single().TokenExpiresAt);
    }

    [Fact]
    public async Task Handle_ReopensAnRfqUnderEvaluation()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _ = await _harness.Send(new PublishRfqCommand(draft.Id));
        ProcurementHarness.SetProperty(_harness.Repository<Rfq>().Items.Single(), nameof(Rfq.Status), RfqStatuses.UnderEvaluation);

        var rfq = await _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, _harness.Now.AddDays(20)));

        Assert.Equal(RfqStatuses.BiddingOpen, rfq.Status);
    }

    [Fact]
    public async Task Handle_RejectsADeadlineInThePast()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, _harness.Now.AddDays(-1))));

        Assert.Equal(["submission_deadline"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsADeadlineThatIsNotLaterThanTheCurrentOne()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, _harness.Now.AddDays(5))));

        Assert.Equal(["submission_deadline"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsACancelledRfq()
    {
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        _ = await _harness.Send(new CancelRfqCommand(draft.Id, null));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, _harness.Now.AddDays(20))));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownRfqAndRejectsAMissingDeadline()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ExtendRfqDeadlineCommand(Guid.NewGuid(), _harness.Now.AddDays(20))));
        var draft = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new ExtendRfqDeadlineCommand(draft.Id, null)));
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<ExtendRfqDeadlineCommand, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
