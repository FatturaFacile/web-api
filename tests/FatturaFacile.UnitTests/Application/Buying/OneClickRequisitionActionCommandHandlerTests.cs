// <copyright file="OneClickRequisitionActionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class OneClickRequisitionActionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    private readonly Guid _approver = Guid.NewGuid();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData("approve", true)]
    [InlineData("reject", false)]
    public async Task Handle_AValidTokenDecidesAsItsApprover(string action, bool approve)
    {
        var requisition = Pending();
        DecideRequisitionCommand? sent = null;
        _harness.Sender
            .Setup(s => s.Send(It.IsAny<IRequest<RequisitionDto>>(), It.IsAny<CancellationToken>()))
            .Callback((IRequest<RequisitionDto> request, CancellationToken _) => sent = (DecideRequisitionCommand)request)
            .ReturnsAsync((RequisitionDto)null!);

        _ = await _harness.Send(new OneClickRequisitionActionCommand(Token(requisition, action), action, "Because", "10.0.0.1", "Agent/1"));

        Assert.NotNull(sent);
        Assert.Equal((requisition.Id, approve, "Because", "10.0.0.1", "Agent/1", RequisitionOneClickPayload.EmailChannel), (sent.Id, sent.Approve, sent.Comment, sent.IpAddress, sent.UserAgent, sent.OneClickChannel));
        Assert.Equal([_approver], _harness.ActedAs);
    }

    [Fact]
    public async Task Handle_AnUnknownTokenIsRefused() =>
        await AssertRefusedAsync(new string('t', 40), "approve", "token", OneClickRequisitionActionCommandHandler.InvalidTokenMessage);

    [Fact]
    public async Task Handle_AnAlteredTokenIsRefused()
    {
        var token = Token(Pending(), "approve");

        await AssertRefusedAsync(token + "0", "approve", "token", OneClickRequisitionActionCommandHandler.InvalidTokenMessage);
    }

    [Fact]
    public async Task Handle_ATokenOfTheOtherActionIsRefused() =>
        await AssertRefusedAsync(Token(Pending(), "approve"), "reject", "action", OneClickRequisitionActionCommandHandler.ActionMismatchMessage);

    [Fact]
    public async Task Handle_AnExpiredTokenIsRefused()
    {
        var token = Token(Pending(), "approve");
        _harness.Now = _harness.Now.AddHours(49);

        await AssertRefusedAsync(token, "approve", "token", OneClickRequisitionActionCommandHandler.ExpiredTokenMessage);
    }

    [Fact]
    public async Task Handle_ATokenOfADecidedLevelIsRefusedAsUsed()
    {
        var requisition = Pending();
        var token = Token(requisition, "approve");
        requisition.AdvanceTo(2);

        await AssertRefusedAsync(token, "approve", "token", OneClickRequisitionActionCommandHandler.UsedTokenMessage);
    }

    [Fact]
    public async Task Handle_ASuspendedOrRemovedApproverIsForbidden()
    {
        var token = Token(Pending(), "approve");
        _harness.People.Setup(p => p.RoleOfAsync(_approver, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new OneClickRequisitionActionCommand(token, "approve")));

        Assert.Empty(_harness.ActedAs);
    }

    private async Task AssertRefusedAsync(string token, string action, string field, string message)
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new OneClickRequisitionActionCommand(token, action, "Reason")));

        Assert.Equal(field, Assert.Single(error.Errors).Key);
        Assert.Equal(message, Assert.Single(error.Errors[field]));
        Assert.Empty(_harness.ActedAs);
    }

    private PurchaseRequisition Pending()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition);
        _harness.StartApproval(requisition);
        _harness.People.Setup(p => p.RoleOfAsync(_approver, It.IsAny<CancellationToken>())).ReturnsAsync("owner");
        return requisition;
    }

    private string Token(PurchaseRequisition requisition, string action) =>
        _harness.Service<RequisitionOneClickTokens>().Issue(new RequisitionOneClickPayload(
            _harness.Tenant,
            requisition.Id,
            requisition.CurrentApprovalLevel!.Value,
            RequisitionOneClickPayload.SubmissionOf(requisition.SubmittedAt),
            _approver,
            action,
            RequisitionOneClickPayload.EmailChannel,
            new DateTimeOffset(_harness.Now.AddHours(48)).ToUnixTimeSeconds()));
}
