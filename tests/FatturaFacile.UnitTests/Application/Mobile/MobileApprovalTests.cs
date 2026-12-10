// <copyright file="MobileApprovalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Approvals;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileApprovalTests
{
    private readonly MobileHarness _h = new();

    [Fact]
    public async Task Inbox_AsksTheEngineForTheStepsOfTheUserAndTheirRole()
    {
        var step = new MobileApprovalStepDto(Guid.NewGuid(), Guid.NewGuid(), "PR-1", "pending", _h.UserId, null, MobileHarness.Now);
        _h.Approvals.Setup(a => a.ListPendingAsync(_h.UserId, It.Is<IReadOnlyCollection<string>>(r => r.SequenceEqual(new[] { "owner" })), 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MobileApprovalPage([step], 11));
        var handler = new ListApprovalsQueryHandler(_h.Approvals.Object, _h.Memberships, _h.CurrentUser.Object, _h.TenantProvider.Object);

        var page = await handler.Handle(new ListApprovalsQuery(2, 10), default);

        Assert.Same(step, Assert.Single(page.Items));
        Assert.Equal(11, page.Total);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Inbox_PassesNoRolesToTheEngineForAUserWithoutMembership()
    {
        var outsider = Guid.NewGuid();
        _h.SignInAs(outsider);
        _h.Approvals.Setup(a => a.ListPendingAsync(outsider, It.Is<IReadOnlyCollection<string>>(r => r.Count == 0), 1, 25, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MobileApprovalPage([], 0));
        var handler = new ListApprovalsQueryHandler(_h.Approvals.Object, _h.Memberships, _h.CurrentUser.Object, _h.TenantProvider.Object);

        var page = await handler.Handle(new ListApprovalsQuery(), default);

        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task Inbox_RequiresASignedInUser()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        var handler = new ListApprovalsQueryHandler(_h.Approvals.Object, _h.Memberships, _h.CurrentUser.Object, _h.TenantProvider.Object);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new ListApprovalsQuery(), default));
    }

    [Fact]
    public async Task Decide_RecordsTheDecisionOfTheUserFromTheirDevice()
    {
        _ = _h.AddDevice(configure: d => d.Platform = MobilePlatforms.Ios);
        _h.UseSession(null, "device-1");
        var step = Guid.NewGuid();
        MobileApprovalDecision? seen = null;
        _h.Approvals.Setup(a => a.DecideAsync(It.IsAny<MobileApprovalDecision>(), It.IsAny<CancellationToken>()))
            .Callback((MobileApprovalDecision decision, CancellationToken _) => seen = decision)
            .ReturnsAsync(new MobileApprovalOutcome(step, "approved"));

        var outcome = await Handler().Handle(new DecideApprovalCommand(step, "approved", "ok", "key-1"), default);

        Assert.Equal(new MobileApprovalOutcome(step, "approved"), outcome);
        Assert.Equal(new MobileApprovalDecision(_h.UserId, step, "approved", "ok", "key-1", "203.0.113.9", "mobile:ios:device-1"), seen);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, default));
    }

    [Fact]
    public async Task Decide_NeedsARegisteredDevice()
    {
        _h.UseSession(null, "unknown");

        var error = await Assert.ThrowsAsync<PreconditionRequiredException>(() => Handler().Handle(new DecideApprovalCommand(Guid.NewGuid(), "approved", null, null), default));

        Assert.Equal("device_not_registered", error.Code);
        _h.Approvals.Verify(a => a.DecideAsync(It.IsAny<MobileApprovalDecision>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Decide_OfAnUnknownStepIsA404()
    {
        _ = _h.AddDevice();
        _h.UseSession(null, "device-1");
        _h.Approvals.Setup(a => a.DecideAsync(It.IsAny<MobileApprovalDecision>(), It.IsAny<CancellationToken>())).ReturnsAsync((MobileApprovalOutcome?)null);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DecideApprovalCommand(Guid.NewGuid(), "rejected", null, null), default));
    }

    [Fact]
    public async Task Decide_LetsTheEngineRefuseTheDecision()
    {
        _ = _h.AddDevice();
        _h.UseSession(null, "device-1");
        _h.Approvals.Setup(a => a.DecideAsync(It.IsAny<MobileApprovalDecision>(), It.IsAny<CancellationToken>())).ThrowsAsync(new ConflictException("approval_not_possible", "Already decided."));

        var error = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new DecideApprovalCommand(Guid.NewGuid(), "approved", null, null), default));

        Assert.Equal("approval_not_possible", error.Code);
    }

    [Fact]
    public async Task Decide_RequiresASignedInUser()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Handler().Handle(new DecideApprovalCommand(Guid.NewGuid(), "approved", null, null), default));
    }

    private DecideApprovalCommandHandler Handler() => new(_h.Resolver, _h.Approvals.Object, _h.CurrentUser.Object, _h.CurrentDevice.Object);
}
