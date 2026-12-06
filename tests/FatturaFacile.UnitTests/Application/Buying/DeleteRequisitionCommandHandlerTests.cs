// <copyright file="DeleteRequisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class DeleteRequisitionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Delete_RemovesTheDraftAndItsLinesOnly()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);
        _ = _harness.AddRequisitionLine(requisition, "A");
        _ = _harness.AddRequisitionLine(requisition, "B");
        var other = _harness.AddRequisition();
        var kept = _harness.AddRequisitionLine(other, "Keep");

        var deleted = await _harness.Send(new DeleteRequisitionCommand(requisition.Id));

        Assert.True(deleted);
        Assert.Same(other, Assert.Single(_harness.Repository<PurchaseRequisition>().Items));
        Assert.Same(kept, Assert.Single(_harness.Repository<PurchaseRequisitionLine>().Items));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_AManagerMayDeleteAnotherUsersDraft()
    {
        _ = _harness.ActAs(TenantRoles.Owner);
        var requisition = _harness.AddRequisition();

        Assert.True(await _harness.Send(new DeleteRequisitionCommand(requisition.Id)));
    }

    [Fact]
    public async Task Delete_AnotherMemberIsForbidden()
    {
        _ = _harness.ActAs(TenantRoles.Member);
        var requisition = _harness.AddRequisition();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DeleteRequisitionCommand(requisition.Id)));

        Assert.Single(_harness.Repository<PurchaseRequisition>().Items);
    }

    [Theory]
    [InlineData(RequisitionStatuses.PendingApproval)]
    [InlineData(RequisitionStatuses.Approved)]
    [InlineData(RequisitionStatuses.Rejected)]
    [InlineData(RequisitionStatuses.BudgetExceededBlocked)]
    public async Task Delete_OnlyADraftCanBeDeleted(string status)
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser, status: status);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new DeleteRequisitionCommand(requisition.Id)));

        Assert.Equal(DeleteRequisitionCommandHandler.NotDraftCode, error.Code);
        Assert.Single(_harness.Repository<PurchaseRequisition>().Items);
    }

    [Fact]
    public async Task Delete_ALockedDraftIsRefusedOnTheLegacyRoutesOnly()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);
        ProcurementHarness.SetProperty(requisition, nameof(PurchaseRequisition.IsLocked), true);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new DeleteRequisitionCommand(requisition.Id, Legacy: true)));
        var deleted = await _harness.Send(new DeleteRequisitionCommand(requisition.Id));

        Assert.Equal(DeleteRequisitionCommandHandler.NotDraftCode, error.Code);
        Assert.True(deleted);
    }

    [Fact]
    public async Task Delete_AnUnknownRequisitionIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteRequisitionCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<DeleteRequisitionCommand, bool>().Handle(null!, CancellationToken.None));
}
