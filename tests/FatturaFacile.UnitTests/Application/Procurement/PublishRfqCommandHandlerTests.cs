// <copyright file="PublishRfqCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PublishRfqCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_OpensBiddingAndGivesEachInvitationAHashedToken()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        var rfq = await _harness.Send(new PublishRfqCommand(draft.Id));

        Assert.Equal(RfqStatuses.BiddingOpen, rfq.Status);
        var invitation = Assert.Single(_harness.Repository<RfqInvitation>().Items);
        Assert.Equal(InvitationStatuses.Sent, invitation.Status);
        Assert.Equal(64, invitation.AccessTokenHash!.Length);
        Assert.Equal(rfq.SubmissionDeadline, invitation.TokenExpiresAt);
        Assert.Contains(_harness.Events, e => string.Equals(e.Name, "published", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_SendsNoNoticeToASupplierWithoutAnEmailAddress()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);

        _ = await _harness.Send(new PublishRfqCommand(draft.Id));

        Assert.Empty(_harness.Notifier.Notices);
    }

    [Fact]
    public async Task Handle_RejectsAnRfqThatIsNotADraft()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        _ = await _harness.Send(new PublishRfqCommand(draft.Id));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PublishRfqCommand(draft.Id)));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsADeadlineThatIsNoLongerInTheFuture()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        _harness.Now = _harness.Now.AddDays(30);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PublishRfqCommand(draft.Id)));

        Assert.Equal(["submission_deadline"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAnRfqWithoutLines()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        _harness.Repository<RfqLine>().Items.Clear();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PublishRfqCommand(draft.Id)));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAnRfqWithoutInvitations()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        _harness.Repository<RfqInvitation>().Items.Clear();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PublishRfqCommand(draft.Id)));

        Assert.Equal(["supplier_ids"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsASupplierThatCannotBeOrderedFromAnymore()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = await _harness.CreateDraftAsync(supplier.Id);
        _ = _harness.AddDocument(supplier.Id, expires: "2026-11-01", mandatory: true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PublishRfqCommand(draft.Id)));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
        Assert.Equal(RfqStatuses.Draft, _harness.Repository<Rfq>().Items.Single().Status);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new PublishRfqCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<PublishRfqCommand, RfqDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
