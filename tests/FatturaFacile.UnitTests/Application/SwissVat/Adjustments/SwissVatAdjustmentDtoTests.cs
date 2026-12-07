// <copyright file="SwissVatAdjustmentDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Application.SwissVat.Adjustments;

public sealed class SwissVatAdjustmentDtoTests
{
    [Fact]
    public void From_FormatsTheAmountsAndKeepsTheDerivedFields()
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("autoconsumo", new DateOnly(2026, 3, 1), "movable", "Laptop", "R-1", 1000m, 8.1m, 2, 50m, 24.3m, "n"));

        var dto = SwissVatAdjustmentDto.From(adjustment);

        Assert.Equal((adjustment.Id, "autoconsumo", "415", "2026-03-01", 2026, "movable", "Laptop", "R-1"), (dto.Id, dto.AdjustmentType, dto.AfcBox, dto.EffectiveDate, dto.FiscalYear, dto.AssetCategory, dto.Description, dto.ReferenceDocument));
        Assert.Equal(("1000.00", "8.10", 2, "50.00", "24.30", "Art. 31 MWSTG", "draft", "n"), (dto.OriginalCostChf, dto.OriginalVatRate, dto.YearsElapsed, dto.PrivateOrExemptRatio, dto.AdjustmentAmountChf, dto.LegalBasis, dto.Status, dto.Notes));
        Assert.Null(dto.SwissVatReturnId);
    }

    [Fact]
    public void From_ShowsMissingOptionalsAsNull()
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("subsidy_reduction", new DateOnly(2026, 3, 1), null, "Grant", null, null, null, null, null, 5m, null));

        var dto = SwissVatAdjustmentDto.From(adjustment);

        Assert.Equal((null, null, null, null, "5.00"), (dto.OriginalCostChf, dto.OriginalVatRate, dto.YearsElapsed, dto.PrivateOrExemptRatio, dto.AdjustmentAmountChf));
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => SwissVatAdjustmentDto.From(null!));
}
