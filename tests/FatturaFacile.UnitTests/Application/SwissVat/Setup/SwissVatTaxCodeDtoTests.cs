// <copyright file="SwissVatTaxCodeDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SwissVatTaxCodeDtoTests
{
    [Fact]
    public void From_ShowsASharedCodeWithFormattedRateAndDates()
    {
        var code = new SwissVatTaxCode("S81");
        code.Revise(new SwissVatTaxCodeValues("Standard", "d", "standard", "none", 8.1m, "303", true, false, "sector", new DateOnly(2024, 1, 1), new DateOnly(2025, 12, 31), true));

        var dto = SwissVatTaxCodeDto.From(code);

        Assert.Equal((code.Id, true, "S81", "Standard", "d", "8.10", "303", true, false, "sector", "2024-01-01", "2025-12-31", true), (dto.Id, dto.IsGlobal, dto.Code, dto.Name, dto.Description, dto.RatePercent, dto.AfcBox, dto.IsBezugsteuer, dto.IsInputTaxDeductible, dto.SssSectorCode, dto.EffectiveFrom, dto.EffectiveTo, dto.IsActive));
        Assert.Equal(("standard", "none"), (dto.RateType, dto.ExemptionType));
    }

    [Fact]
    public void From_ShowsATenantCodeAsNotGlobalWithAnOpenEnd()
    {
        var code = new SwissVatTaxCode("T1");
        code.AssignTenant(Guid.NewGuid());
        code.Revise(new SwissVatTaxCodeValues("Own", null, "reduced", "none", 2.6m, "311", false, true, null, new DateOnly(2024, 1, 1), null, true));

        var dto = SwissVatTaxCodeDto.From(code);

        Assert.Equal((false, null), (dto.IsGlobal, dto.EffectiveTo));
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => SwissVatTaxCodeDto.From(null!));
}
