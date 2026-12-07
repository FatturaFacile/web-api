// <copyright file="SaveInputTaxAdjustmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Adjustments;

public sealed class SaveInputTaxAdjustmentCommandHandlerTests
{
    private readonly InMemoryRepository<SwissVatInputTaxAdjustment> _adjustments = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SaveInputTaxAdjustmentCommandHandlerTests()
    {
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Handle_CreatesADraftWithTheAmountWorkedOutFromTheCostAndTheRate()
    {
        var dto = await Handler().Handle(Creation(), CancellationToken.None);

        _ = Assert.Single(_adjustments.Added);
        Assert.Equal(("draft", "415", "Art. 31 MWSTG", 2026, "81.00"), (dto.Status, dto.AfcBox, dto.LegalBasis, dto.FiscalYear, dto.AdjustmentAmountChf));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesADraftWithTheAmountThatWasSent()
    {
        var dto = await Handler().Handle(
            new SaveInputTaxAdjustmentCommand
            {
                AdjustmentType = Some<string?>("subsidy_reduction"),
                EffectiveDate = Some<DateOnly?>(new DateOnly(2026, 5, 1)),
                Description = Some<string?>("Grant"),
                AdjustmentAmountChf = Some<decimal?>(12.5m),
                AssetCategory = Some<string?>("general"),
                ReferenceDocument = Some<string?>("R-9"),
                YearsElapsed = Some<int?>(1),
                PrivateOrExemptRatio = Some<decimal?>(25m),
                Notes = Some<string?>("n"),
            },
            CancellationToken.None);

        Assert.Equal(("12.50", "420", "general", "R-9", 1, "25.00", "n"), (dto.AdjustmentAmountChf, dto.AfcBox, dto.AssetCategory, dto.ReferenceDocument, dto.YearsElapsed, dto.PrivateOrExemptRatio, dto.Notes));
    }

    [Fact]
    public async Task Handle_RefusesACreationWithoutAnAmountOrTheMeansToWorkItOut()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(Creation() with { OriginalCostChf = Some<decimal?>(null) }, CancellationToken.None));

        Assert.Equal(["adjustment_amount_chf"], error.Errors.Keys);
        Assert.Empty(_adjustments.Added);
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheStoredAmountWhenNoInputOfTheFormulaChanged()
    {
        var adjustment = AddAdjustment(amount: 99m);

        var dto = await Handler().Handle(new SaveInputTaxAdjustmentCommand(adjustment.Id) { Description = Some<string?>("Renamed"), Notes = Some<string?>("n"), ReferenceDocument = Some<string?>("R-2"), EffectiveDate = Some<DateOnly?>(new DateOnly(2027, 1, 1)) }, CancellationToken.None);

        Assert.Equal(("Renamed", "99.00", 2027, "n", "R-2"), (dto.Description, dto.AdjustmentAmountChf, dto.FiscalYear, dto.Notes, dto.ReferenceDocument));
    }

    [Theory]
    [InlineData("cost")]
    [InlineData("rate")]
    [InlineData("years")]
    [InlineData("ratio")]
    [InlineData("category")]
    [InlineData("type")]
    public async Task Handle_UpdateRecalculatesTheAmountWhenAnInputOfTheFormulaChanges(string which)
    {
        var adjustment = AddAdjustment(amount: 99m);
        var command = which switch
        {
            "cost" => new SaveInputTaxAdjustmentCommand(adjustment.Id) { OriginalCostChf = Some<decimal?>(2000m) },
            "rate" => new SaveInputTaxAdjustmentCommand(adjustment.Id) { OriginalVatRate = Some<decimal?>(2.6m) },
            "years" => new SaveInputTaxAdjustmentCommand(adjustment.Id) { YearsElapsed = Some<int?>(1) },
            "ratio" => new SaveInputTaxAdjustmentCommand(adjustment.Id) { PrivateOrExemptRatio = Some<decimal?>(50m) },
            "category" => new SaveInputTaxAdjustmentCommand(adjustment.Id) { AssetCategory = Some<string?>("real_estate") },
            _ => new SaveInputTaxAdjustmentCommand(adjustment.Id) { AdjustmentType = Some<string?>("mixed_use_reduction") },
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.NotEqual("99.00", dto.AdjustmentAmountChf);
    }

    [Fact]
    public async Task Handle_UpdateUsesAnAmountThatWasSentEvenWhenTheInputsChange()
    {
        var adjustment = AddAdjustment(amount: 99m);

        var dto = await Handler().Handle(new SaveInputTaxAdjustmentCommand(adjustment.Id) { OriginalCostChf = Some<decimal?>(2000m), AdjustmentAmountChf = Some<decimal?>(7m) }, CancellationToken.None);

        Assert.Equal("7.00", dto.AdjustmentAmountChf);
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheStoredAmountWhenTheCostIsClearedAndTheFormulaCannotRun()
    {
        var adjustment = AddAdjustment(amount: 99m);

        var dto = await Handler().Handle(new SaveInputTaxAdjustmentCommand(adjustment.Id) { OriginalCostChf = Some<decimal?>(null) }, CancellationToken.None);

        Assert.Equal(("99.00", null), (dto.AdjustmentAmountChf, dto.OriginalCostChf));
    }

    [Fact]
    public async Task Handle_UpdateRefusesAnApprovedAdjustment()
    {
        var adjustment = AddAdjustment(99m);
        adjustment.Approve(null);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new SaveInputTaxAdjustmentCommand(adjustment.Id), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.AdjustmentLocked, error.Code);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingAdjustmentIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveInputTaxAdjustmentCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.AdjustmentNotFound, error.Code);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveInputTaxAdjustmentCommand Creation() => new()
    {
        AdjustmentType = Some<string?>("autoconsumo"),
        EffectiveDate = Some<DateOnly?>(new DateOnly(2026, 3, 1)),
        Description = Some<string?>("Laptop"),
        OriginalCostChf = Some<decimal?>(1000m),
        OriginalVatRate = Some<decimal?>(8.1m),
    };

    private SwissVatInputTaxAdjustment AddAdjustment(decimal amount)
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("autoconsumo", new DateOnly(2026, 3, 1), "movable", "Laptop", null, 1000m, 8.1m, 0, null, amount, null));
        _adjustments.Items.Add(adjustment);
        return adjustment;
    }

    private SaveInputTaxAdjustmentCommandHandler Handler() => new(_adjustments, _unitOfWork.Object);
}
