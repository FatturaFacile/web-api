// <copyright file="DeclineRfqInvitationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeclineRfqInvitationCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_DeclinesTheInvitationAndRecordsTheReason()
    {
        var (token, rfq, _) = await _harness.PublishWithTokenAsync();

        var invitation = await _harness.Send(new DeclineRfqInvitationCommand(token, "  No capacity  "));

        Assert.Equal(InvitationStatuses.Declined, invitation.Status);
        Assert.Equal("No capacity", invitation.DeclinedReason);
        Assert.Equal(InvitationStatuses.Declined, _harness.Repository<RfqInvitation>().Items.Single().Status);
        Assert.Contains(_harness.Events, e => e.DocumentId == rfq.Id && string.Equals(e.Name, "invitation_declined", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_AcceptsNoReason()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();

        var invitation = await _harness.Send(new DeclineRfqInvitationCommand(token, null));

        Assert.Null(invitation.DeclinedReason);
    }

    [Fact]
    public async Task Handle_RejectsAnInvitationThatWasAlreadyDeclined()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        _ = await _harness.Send(new DeclineRfqInvitationCommand(token, null));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new DeclineRfqInvitationCommand(token, null)));

        Assert.Equal(["invitation"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAnRfqThatIsNoLongerOpen()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        ProcurementHarness.SetProperty(_harness.Repository<Rfq>().Items.Single(), nameof(Rfq.Status), RfqStatuses.UnderEvaluation);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new DeclineRfqInvitationCommand(token, null)));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownToken()
    {
        _ = await _harness.PublishWithTokenAsync();

        await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(new DeclineRfqInvitationCommand(RfqTokens.NewToken(), null)));
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<DeclineRfqInvitationCommand, RfqInvitationDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
