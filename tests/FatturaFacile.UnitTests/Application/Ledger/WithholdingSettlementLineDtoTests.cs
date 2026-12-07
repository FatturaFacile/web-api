// <copyright file="WithholdingSettlementLineDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingSettlementLineDtoTests
{
    [Fact]
    public void From_FormatsTheAmountsAsFixedDecimalTexts()
    {
        var line = new WithholdingSettlementLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "FT-1", new DateOnly(2026, 3, 10), "RT01", new WithholdingLineAmounts("A", "1040", 1220m, 1000m, 20m, 200m, DetailAssumed: true));

        var dto = WithholdingSettlementLineDto.From(line);

        Assert.Equal((line.PassiveInvoiceId, line.SupplierPaymentId, line.SupplierId, "FT-1", "2026-03-10", "RT01", "A", "1040"), (dto.PassiveInvoiceId, dto.SupplierPaymentId, dto.SupplierId, dto.InvoiceNumber, dto.PaidAt, dto.WithholdingType, dto.Reason, dto.F24Code));
        Assert.Equal(("1220.00", "1000.00", "20.00", "200.00", true), (dto.GrossPaid, dto.TaxableAmount, dto.RatePercent, dto.WithheldAmount, dto.DetailAssumed));
    }

    [Fact]
    public void From_ALineWithoutARateHasNoRateText()
    {
        var line = new WithholdingSettlementLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "FT-1", new DateOnly(2026, 3, 10), "RT01", new WithholdingLineAmounts(null, null, 10m, 10m, null, 1m, DetailAssumed: false));

        Assert.Null(WithholdingSettlementLineDto.From(line).RatePercent);
    }

    [Fact]
    public void From_RejectsAMissingLine() =>
        Assert.Throws<ArgumentNullException>(() => WithholdingSettlementLineDto.From(null!));
}
