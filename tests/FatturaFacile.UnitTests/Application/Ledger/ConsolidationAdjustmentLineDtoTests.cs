// <copyright file="ConsolidationAdjustmentLineDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationAdjustmentLineDtoTests
{
    [Fact]
    public void From_WritesTheAmountsWithFourDecimals()
    {
        var member = Guid.NewGuid();
        var line = new ConsolidationAdjustmentLine(Guid.NewGuid(), Guid.NewGuid(), 1, member, "1000", "Cash", "asset", 12.5m, 0m);

        var dto = ConsolidationAdjustmentLineDto.From(line);

        Assert.Equal((member, "1000", "Cash", "asset", "12.5000", "0.0000"), (dto.EntityTenantId, dto.AccountCode, dto.AccountName, dto.AccountType, dto.Debit, dto.Credit));
    }

    [Fact]
    public void From_KeepsALineOfNoMemberAndACredit()
    {
        var line = new ConsolidationAdjustmentLine(Guid.NewGuid(), Guid.NewGuid(), 2, entityTenantId: null, "3000", "Equity", "equity", 0m, 7m);

        var dto = ConsolidationAdjustmentLineDto.From(line);

        Assert.Null(dto.EntityTenantId);
        Assert.Equal(("0.0000", "7.0000"), (dto.Debit, dto.Credit));
    }

    [Fact]
    public void From_RejectsANullLine() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationAdjustmentLineDto.From(null!));
}
