// <copyright file="ApproveInputTaxAdjustmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Adjustments;

public sealed class ApproveInputTaxAdjustmentCommandHandlerTests
{
    private readonly InMemoryRepository<SwissVatInputTaxAdjustment> _adjustments = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ApproveInputTaxAdjustmentCommandHandlerTests()
    {
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Handle_ApprovesADraftAndRecordsTheUser()
    {
        var user = Guid.NewGuid();
        _ = _user.SetupGet(u => u.UserId).Returns(user);
        var adjustment = Add();

        var dto = await Handler().Handle(new ApproveInputTaxAdjustmentCommand(adjustment.Id), CancellationToken.None);

        Assert.Equal("approved", dto.Status);
        Assert.Equal(user, adjustment.ApprovedBy);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesAnAdjustmentThatIsAlreadyApproved()
    {
        var adjustment = Add();
        adjustment.Approve(null);

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new ApproveInputTaxAdjustmentCommand(adjustment.Id), CancellationToken.None));
    }

    [Fact]
    public Task Handle_AMissingAdjustmentIsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ApproveInputTaxAdjustmentCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private SwissVatInputTaxAdjustment Add()
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("autoconsumo", new DateOnly(2026, 3, 1), null, "Laptop", null, null, null, null, null, 10m, null));
        _adjustments.Items.Add(adjustment);
        return adjustment;
    }

    private ApproveInputTaxAdjustmentCommandHandler Handler() => new(_adjustments, _user.Object, _unitOfWork.Object);
}
