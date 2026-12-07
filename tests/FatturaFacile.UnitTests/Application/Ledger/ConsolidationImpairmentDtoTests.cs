// <copyright file="ConsolidationImpairmentDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationImpairmentDtoTests
{
    [Fact]
    public void From_CopiesTheImpairment()
    {
        var impairment = new ConsolidationGoodwillImpairment(Guid.NewGuid(), 2026, 12.5m);

        var dto = ConsolidationImpairmentDto.From(impairment);

        Assert.Equal((impairment.Id, 2026, "12.5000"), (dto.Id, dto.FiscalYear, dto.Amount));
    }

    [Fact]
    public void From_RejectsANullImpairment() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationImpairmentDto.From(null!));
}
