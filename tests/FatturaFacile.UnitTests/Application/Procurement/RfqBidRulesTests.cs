// <copyright file="RfqBidRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqBidRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly Rfq _rfq = OpenRfq();
    private readonly RfqInvitation _invitation;
    private readonly RfqLine _line;

    public RfqBidRulesTests()
    {
        _invitation = new RfqInvitation(_rfq.Id, Guid.NewGuid());
        _line = new RfqLine(_rfq.Id, 1, "Laptop", 5m);
    }

    [Fact]
    public void Check_AcceptsAFinalBidOnAnOpenRfq()
    {
        var exception = Record.Exception(() => RfqBidRules.Check(_rfq, _invitation, Command(Quoted(10m)), [_line], existing: null, Now));

        Assert.Null(exception);
    }

    [Fact]
    public void Check_RejectsAnRfqThatIsNotOpenForBidding()
    {
        _rfq.Cancel();

        Assert.Equal(["status"], Fail(Command(Quoted(10m))));
    }

    [Fact]
    public void Check_RejectsABidAfterTheDeadline() =>
        Assert.Equal(["submission_deadline"], FailAt(Command(Quoted(10m)), Now.AddDays(30)));

    [Fact]
    public void Check_RejectsAnInvitationThatCannotBidAnymore()
    {
        _invitation.Decline("no", Now);

        Assert.Equal(["invitation"], Fail(Command(Quoted(10m))));
    }

    [Fact]
    public void Check_RejectsRevertingASubmittedBidToDraft()
    {
        var bid = new RfqBid(_rfq.Id, _invitation.SupplierId, _invitation.Id);
        bid.SetStatus(InvitationStatuses.BidSubmittedStatus);
        var draft = Command(Quoted(10m)) with { Action = "draft" };

        Assert.Equal(["action"], Fail(draft, bid));
    }

    [Fact]
    public void Check_AllowsRevisingADraftBidAsDraft()
    {
        var bid = new RfqBid(_rfq.Id, _invitation.SupplierId, _invitation.Id);
        var draft = Command(Quoted(10m)) with { Action = "draft" };

        Assert.Null(Record.Exception(() => RfqBidRules.Check(_rfq, _invitation, draft, [_line], bid, Now)));
    }

    [Fact]
    public void Check_RejectsALineThatDoesNotBelongToTheRfq()
    {
        var command = Command(new RfqBidLineInput { RfqLineId = Guid.NewGuid(), UnitPrice = 1m });

        Assert.Equal(["lines.0.rfq_line_id"], Fail(command));
    }

    [Fact]
    public void Check_RejectsADuplicateLine()
    {
        var command = Command(Quoted(10m), Quoted(11m));

        Assert.Equal(["lines.1.rfq_line_id"], Fail(command));
    }

    [Fact]
    public void Check_RequiresAPriceOnQuotedLinesOfAFinalBid()
    {
        var command = Command(new RfqBidLineInput { RfqLineId = _line.Id });

        Assert.Equal(["lines.0.unit_price"], Fail(command));
    }

    [Fact]
    public void Check_AllowsAMissingPriceOnADraft()
    {
        var draft = Command(new RfqBidLineInput { RfqLineId = _line.Id }) with { Action = "draft" };

        Assert.Null(Record.Exception(() => RfqBidRules.Check(_rfq, _invitation, draft, [_line], existing: null, Now)));
    }

    [Fact]
    public void Check_RequiresAtLeastOneQuotedLineToSubmit()
    {
        var command = Command(new RfqBidLineInput { RfqLineId = _line.Id, IsNoBid = true });

        Assert.Equal(["lines"], Fail(command));
    }

    [Fact]
    public void Check_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => RfqBidRules.Check(null!, _invitation, Command(), [_line], null, Now));
        Assert.Throws<ArgumentNullException>(() => RfqBidRules.Check(_rfq, null!, Command(), [_line], null, Now));
        Assert.Throws<ArgumentNullException>(() => RfqBidRules.Check(_rfq, _invitation, null!, [_line], null, Now));
        Assert.Throws<ArgumentNullException>(() => RfqBidRules.Check(_rfq, _invitation, Command(), null!, null, Now));
    }

    private static Rfq OpenRfq()
    {
        var rfq = new Rfq("RFQ-1", "Laptops");
        rfq.Revise(new RfqHeader("Laptops", null, "EUR", null, new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc), null, EvaluationWeights.Default, SealedBidding: false, CostCenterId: null, Notes: null));
        rfq.Publish(new DateOnly(2026, 12, 1), new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc));
        return rfq;
    }

    private static SubmitRfqBidCommand Command(params RfqBidLineInput[] lines) => new("token") { Lines = lines };

    private RfqBidLineInput Quoted(decimal price) => new() { RfqLineId = _line.Id, UnitPrice = price, QuotedQuantity = 5m };

    private string[] Fail(SubmitRfqBidCommand command, RfqBid? existing = null) => FailAt(command, Now, existing);

    private string[] FailAt(SubmitRfqBidCommand command, DateTime at, RfqBid? existing = null) =>
        [.. Assert.Throws<RequestValidationException>(() => RfqBidRules.Check(_rfq, _invitation, command, [_line], existing, at)).Errors.Keys];
}
