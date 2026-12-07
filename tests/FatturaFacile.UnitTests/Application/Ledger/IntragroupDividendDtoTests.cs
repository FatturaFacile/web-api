// <copyright file="IntragroupDividendDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntragroupDividendDtoTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public void From_CopiesTheDividendWithTextDateAndAmount()
    {
        var group = _harness.AddGroup();
        var dividend = _harness.AddDividend(group, _harness.Parent, _harness.Subsidiary);

        var dto = IntragroupDividendDto.From(dividend);

        Assert.Equal((dividend.Id, group.Id, _harness.Parent.Id, _harness.Subsidiary.Id), (dto.Id, dto.GroupId, dto.PayerTenantId, dto.ReceiverTenantId));
        Assert.Equal(("2026-01-15", "100.0000", dividend.IncomeAccountId, dividend.EquityAccountId), (dto.DividendDate, dto.Amount, dto.IncomeAccountId, dto.EquityAccountId));
    }

    [Fact]
    public void From_RejectsANullDividend() =>
        Assert.Throws<ArgumentNullException>(() => IntragroupDividendDto.From(null!));
}
