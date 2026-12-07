// <copyright file="WithholdingSettlementLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class WithholdingSettlementLineTests
{
    [Fact]
    public void Constructor_KeepsTheIdentityAndTheAmounts()
    {
        var (settlement, invoice, payment, supplier) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        var line = new WithholdingSettlementLine(settlement, invoice, payment, supplier, " FT-9 ", new DateOnly(2026, 3, 10), "RT01", new WithholdingLineAmounts(" A ", "1040", 1220m, 1000m, 20m, 200m, DetailAssumed: true));

        Assert.Equal((settlement, invoice, payment, supplier), (line.WithholdingSettlementId, line.PassiveInvoiceId, line.SupplierPaymentId, line.SupplierId));
        Assert.Equal(("FT-9", new DateOnly(2026, 3, 10), "RT01", "A", "1040"), (line.InvoiceNumber, line.PaidAt, line.WithholdingType, line.Reason, line.F24Code));
        Assert.Equal((1220m, 1000m, 20m, 200m, true), (line.GrossPaid, line.TaxableAmount, line.RatePercent, line.WithheldAmount, line.DetailAssumed));
    }

    [Fact]
    public void Constructor_AllowsNoReasonNoF24CodeAndNoRate()
    {
        var line = Line(new WithholdingLineAmounts(null, null, 10m, 10m, null, 1m, DetailAssumed: false));

        Assert.Equal((null, null, null), (line.Reason, line.F24Code, line.RatePercent));
    }

    [Fact]
    public void Constructor_RejectsMissingAmounts() =>
        Assert.Throws<ArgumentNullException>(() => Line(null!));

    [Fact]
    public void Constructor_RejectsABlankInvoiceNumber() =>
        Assert.ThrowsAny<ArgumentException>(() => new WithholdingSettlementLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), " ", new DateOnly(2026, 3, 10), "RT01", new WithholdingLineAmounts(null, null, 1m, 1m, null, 1m, DetailAssumed: false)));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var line = Line(new WithholdingLineAmounts(null, null, 1m, 1m, null, 1m, DetailAssumed: false));
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }

    private static WithholdingSettlementLine Line(WithholdingLineAmounts amounts) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "FT-1", new DateOnly(2026, 3, 10), "RT01", amounts);
}
