// <copyright file="SubmitRfqBidCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SubmitRfqBidCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private string _token = string.Empty;
    private Rfq _rfq = null!;
    private RfqLine _line = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_SubmitsTheBidMarksTheInvitationAndScoresTheBids()
    {
        await SeedAsync();

        var dto = await _harness.Send(Command());

        Assert.Equal((InvitationStatuses.BidSubmittedStatus, false), (dto.Status, dto.IsRedacted));
        Assert.Equal(_harness.Now, dto.SubmittedAt);
        var line = Assert.Single(dto.Lines!);
        Assert.Equal((_line.Id, "10.0000"), (line.RfqLineId, line.UnitPrice));
        var invitation = _harness.Repository<RfqInvitation>().Items.Single();
        Assert.Equal((InvitationStatuses.BidSubmitted, _harness.Now), (invitation.Status, invitation.SubmittedAt));
        Assert.NotNull(dto.WeightedOverallScore);
        Assert.NotNull(_harness.Repository<RfqBid>().Items.Single().WeightedOverallScore);
        Assert.Contains(_harness.Events, e => e.DocumentId == _rfq.Id && string.Equals(e.Name, "bid_submitted", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_SavesADraftWithoutMarkingTheInvitationOrScoring()
    {
        await SeedAsync();

        var dto = await _harness.Send(Command() with { Action = SubmitRfqBidCommand.DraftAction });

        Assert.Equal(InvitationStatuses.BidDraft, dto.Status);
        Assert.Null(dto.SubmittedAt);
        Assert.Null(dto.WeightedOverallScore);
        var invitation = _harness.Repository<RfqInvitation>().Items.Single();
        Assert.Equal(InvitationStatuses.Sent, invitation.Status);
        Assert.Null(invitation.SubmittedAt);
        Assert.Contains(_harness.Events, e => e.DocumentId == _rfq.Id && string.Equals(e.Name, "bid_draft_saved", StringComparison.Ordinal));
        Assert.DoesNotContain(_harness.Events, e => string.Equals(e.Name, "bid_submitted", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_TurnsADraftIntoASubmissionAndLaterSubmissionsIntoRevisions()
    {
        await SeedAsync();
        _ = await _harness.Send(Command() with { Action = SubmitRfqBidCommand.DraftAction });

        var submitted = await _harness.Send(Command());
        var revised = await _harness.Send(Command() with { Lines = [new RfqBidLineInput { RfqLineId = _line.Id, UnitPrice = 8m }] });

        Assert.Equal(InvitationStatuses.BidSubmittedStatus, submitted.Status);
        Assert.Equal(InvitationStatuses.BidRevised, revised.Status);
        Assert.Equal(submitted.Id, revised.Id);
        Assert.Single(_harness.Repository<RfqBid>().Items);
        Assert.Equal("8.0000", Assert.Single(revised.Lines!).UnitPrice);
    }

    [Fact]
    public async Task Handle_RefusesToTurnASubmittedBidBackIntoADraft()
    {
        await SeedAsync();
        _ = await _harness.Send(Command());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with { Action = SubmitRfqBidCommand.DraftAction }));

        Assert.Equal(["action"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesABidOnceTheRfqIsNoLongerOpen()
    {
        await SeedAsync();
        ProcurementHarness.SetProperty(_rfq, nameof(Rfq.Status), RfqStatuses.UnderEvaluation);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command()));

        Assert.Equal(["status"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<RfqBid>().Items);
    }

    [Fact]
    public async Task Handle_RefusesABidAfterTheDeadline()
    {
        await SeedAsync();
        _rfq.ExtendDeadline(_harness.Now.AddMinutes(-1));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command()));

        Assert.Equal(["submission_deadline"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesABidOfASupplierThatDeclined()
    {
        await SeedAsync();
        _harness.Repository<RfqInvitation>().Items.Single().Decline("busy", _harness.Now);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command()));

        Assert.Equal(["invitation"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesALineOfAnotherRfq()
    {
        await SeedAsync();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with { Lines = [new RfqBidLineInput { RfqLineId = Guid.NewGuid(), UnitPrice = 1m }] }));

        Assert.Equal(["lines.0.rfq_line_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesASubmissionWithoutAQuotedLine()
    {
        await SeedAsync();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(Command() with { Lines = [new RfqBidLineInput { RfqLineId = _line.Id, IsNoBid = true }] }));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesAnUnknownToken()
    {
        await SeedAsync();

        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(Command() with { Token = RfqTokens.NewToken() }));

        Assert.Equal(RfqPortalAccess.InvalidTokenCode, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<SubmitRfqBidCommand, RfqBidDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private SubmitRfqBidCommand Command() => new(_token)
    {
        Lines = [new RfqBidLineInput { RfqLineId = _line.Id, UnitPrice = 10m, LeadTimeDays = 4 }],
    };

    private async Task SeedAsync()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        _token = token;
        _rfq = _harness.TheRfq();
        _line = _harness.Repository<RfqLine>().Items.Single();
    }
}
