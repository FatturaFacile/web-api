// <copyright file="DeleteInputTaxAdjustmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Adjustments;

public sealed class DeleteInputTaxAdjustmentCommandHandlerTests
{
    private readonly InMemoryRepository<SwissVatInputTaxAdjustment> _adjustments = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public DeleteInputTaxAdjustmentCommandHandlerTests()
    {
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Handle_DeletesADraft()
    {
        var adjustment = Add();

        var deleted = await Handler().Handle(new DeleteInputTaxAdjustmentCommand(adjustment.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_adjustments.Items);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesAnApprovedAdjustment()
    {
        var adjustment = Add();
        adjustment.Approve(null);

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new DeleteInputTaxAdjustmentCommand(adjustment.Id), CancellationToken.None));

        _ = Assert.Single(_adjustments.Items);
    }

    [Fact]
    public Task Handle_AMissingAdjustmentIsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteInputTaxAdjustmentCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private SwissVatInputTaxAdjustment Add()
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("autoconsumo", new DateOnly(2026, 3, 1), null, "Laptop", null, null, null, null, null, 10m, null));
        _adjustments.Items.Add(adjustment);
        return adjustment;
    }

    private DeleteInputTaxAdjustmentCommandHandler Handler() => new(_adjustments, _unitOfWork.Object);
}
