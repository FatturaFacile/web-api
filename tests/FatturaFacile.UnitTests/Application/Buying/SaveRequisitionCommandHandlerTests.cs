// <copyright file="SaveRequisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class SaveRequisitionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_NumbersTheRequisitionWritesItAndRecordsTheEvent()
    {
        var command = new SaveRequisitionCommand
        {
            Title = new Optional<string?>("Laptops"),
            Urgency = new Optional<string?>("high"),
            Currency = new Optional<string?>("chf"),
            Lines = Lines(RequisitionFixtures.LineInput("Laptop", 2m, 500m)),
        };

        var dto = await _harness.Send(command);

        Assert.Equal(("PR-2026-0001", "Laptops", "high", "CHF", 1000m, RequisitionStatuses.Draft), (dto.RequisitionNumber, dto.Title, dto.Urgency, dto.Currency, dto.TotalEstimatedAmount, dto.Status));
        Assert.Equal((_harness.ActingUser, _harness.Tenant), (dto.RequesterUserId, dto.TenantId));
        Assert.Equal(new DateOnly(2026, 12, 15), dto.RequestedDeliveryDate);
        Assert.Equal("Laptop", Assert.Single(dto.Lines!).Description);
        var (type, id, name, _) = Assert.Single(_harness.Events);
        Assert.Equal((DocumentTypes.PurchaseRequisition, dto.Id, "created"), (type, id, name));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_TakesEveryHeaderFieldOfTheRequest()
    {
        var (department, costCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var command = new SaveRequisitionCommand
        {
            DepartmentId = new Optional<Guid?>(department),
            CostCenterId = new Optional<Guid?>(costCenter),
            ProjectId = new Optional<Guid?>(project),
            RequestedDeliveryDate = new Optional<DateOnly?>(new DateOnly(2027, 3, 1)),
            EconomicJustification = new Optional<string?>("Growth"),
            Notes = new Optional<string?>("Handle with care"),
            Lines = Lines(RequisitionFixtures.LineInput()),
        };

        var dto = await _harness.Send(command);

        Assert.Equal((department, costCenter, project, new DateOnly(2027, 3, 1)), (dto.DepartmentId, dto.CostCenterId, dto.ProjectId, dto.RequestedDeliveryDate));
        Assert.Equal(("Growth", "Handle with care", "normal", "EUR"), (dto.EconomicJustification, dto.Notes, dto.Urgency, dto.Currency));
        Assert.Equal("Growth", dto.Title);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSentAndKeepsTheLines()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser, configure: r => r.Revise(new RequisitionHeader("Old", null, null, null, "low", new DateOnly(2027, 5, 5), "Why", "EUR", "N")));
        _ = _harness.AddRequisitionLine(requisition, "Chairs", 4m, 10m);
        var command = new SaveRequisitionCommand(requisition.Id) { Title = new Optional<string?>("New"), Notes = new Optional<string?>(null) };

        var dto = await _harness.Send(command);

        Assert.Equal(("New", "low", "Why", null, 40m), (dto.Title, dto.Urgency, dto.EconomicJustification, dto.Notes, dto.TotalEstimatedAmount));
        Assert.Equal(new DateOnly(2027, 5, 5), dto.RequestedDeliveryDate);
        Assert.Equal("Chairs", Assert.Single(dto.Lines!).Description);
        Assert.Empty(_harness.Events);
    }

    [Fact]
    public async Task Update_SentLinesReplaceTheStoredOnesAndRefreshTheTotal()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);
        _ = _harness.AddRequisitionLine(requisition, "Old", 1m, 1m);
        var command = new SaveRequisitionCommand(requisition.Id) { Lines = Lines(RequisitionFixtures.LineInput("New", 3m, 2m)) };

        var dto = await _harness.Send(command);

        Assert.Equal(6m, dto.TotalEstimatedAmount);
        Assert.Equal("New", Assert.Single(dto.Lines!).Description);
    }

    [Fact]
    public async Task Update_ADeliveryDateSentAsNullKeepsTheCurrentOne()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);
        var command = new SaveRequisitionCommand(requisition.Id) { RequestedDeliveryDate = new Optional<DateOnly?>(null) };

        var dto = await _harness.Send(command);

        Assert.Equal(new DateOnly(2026, 12, 20), dto.RequestedDeliveryDate);
    }

    [Fact]
    public async Task Update_AManagerMayChangeAnotherUsersRequisition()
    {
        _ = _harness.ActAs(TenantRoles.Admin);
        var requisition = _harness.AddRequisition();

        var dto = await _harness.Send(new SaveRequisitionCommand(requisition.Id) { Title = new Optional<string?>("Managed") });

        Assert.Equal("Managed", dto.Title);
    }

    [Fact]
    public async Task Update_AnotherMemberIsForbidden()
    {
        _ = _harness.ActAs(TenantRoles.Member);
        var requisition = _harness.AddRequisition();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new SaveRequisitionCommand(requisition.Id)));
    }

    [Theory]
    [InlineData(RequisitionStatuses.PendingApproval)]
    [InlineData(RequisitionStatuses.Approved)]
    [InlineData(RequisitionStatuses.Rejected)]
    public async Task Update_ARequisitionThatIsNotEditableIsRefused(string status)
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser, status: status);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new SaveRequisitionCommand(requisition.Id)));

        Assert.Equal(SaveRequisitionCommandHandler.NotEditableCode, error.Code);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_ALockedRequisitionIsRefused()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);
        requisition.StartApproval("[]", 1, _harness.Now);
        ProcurementHarness.SetProperty(requisition, nameof(PurchaseRequisition.Status), RequisitionStatuses.Draft);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new SaveRequisitionCommand(requisition.Id)));

        Assert.Equal(SaveRequisitionCommandHandler.NotEditableCode, error.Code);
    }

    [Fact]
    public async Task Update_TheLegacyRoutesReopenARejectedRequisition()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Rejected);

        var dto = await _harness.Send(new SaveRequisitionCommand(requisition.Id, Legacy: true) { Title = new Optional<string?>("Again") });

        Assert.Equal((RequisitionStatuses.Draft, "Again"), (dto.Status, dto.Title));
    }

    [Fact]
    public async Task Update_AnUnknownRequisitionIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new SaveRequisitionCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<SaveRequisitionCommand, RequisitionDto>().Handle(null!, CancellationToken.None));

    private static Optional<IReadOnlyList<RequisitionLineInput>?> Lines(params RequisitionLineInput[] inputs) => new(inputs);
}
