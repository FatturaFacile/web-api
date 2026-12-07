// <copyright file="ConsolidationFairValueAdjustmentDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationFairValueAdjustmentDtoTests
{
    [Fact]
    public void From_CopiesTheAdjustment()
    {
        var adjustment = new ConsolidationFairValueAdjustment(Guid.NewGuid(), "2000", "Land", "liability", -3m, 7);

        var dto = ConsolidationFairValueAdjustmentDto.From(adjustment);

        Assert.Equal((adjustment.Id, "2000", "Land", "liability", "-3.0000", 7), (dto.Id, dto.AccountCode, dto.AccountName, dto.AccountType, dto.Amount, dto.UsefulLifeYears));
    }

    [Fact]
    public void From_RejectsANullAdjustment() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationFairValueAdjustmentDto.From(null!));
}
