// <copyright file="CancelRequisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class CancelRequisitionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(RequisitionStatuses.Draft)]
    [InlineData(RequisitionStatuses.PendingApproval)]
    [InlineData(RequisitionStatuses.Approved)]
    [InlineData(RequisitionStatuses.Rejected)]
    [InlineData(RequisitionStatuses.PartiallyConverted)]
    public async Task Cancel_CancelsARequisitionThatIsNotFinal(string status)
    {
        var requisition = _harness.AddRequisition(status: status);

        var dto = await _harness.Send(new CancelRequisitionCommand(requisition.Id));

        Assert.Equal((RequisitionStatuses.Cancelled, _harness.Now, false), (dto.Status, dto.CancelledAt, dto.IsLocked));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(RequisitionStatuses.Converted)]
    [InlineData(RequisitionStatuses.Ordered)]
    [InlineData(RequisitionStatuses.Cancelled)]
    public async Task Cancel_AFinalRequisitionIsRefused(string status)
    {
        var requisition = _harness.AddRequisition(status: status);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new CancelRequisitionCommand(requisition.Id)));

        Assert.Equal(CancelRequisitionCommandHandler.NotCancellableCode, error.Code);
        Assert.Equal(status, requisition.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Cancel_AnUnknownRequisitionIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new CancelRequisitionCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<CancelRequisitionCommand, RequisitionDto>().Handle(null!, CancellationToken.None));
}
