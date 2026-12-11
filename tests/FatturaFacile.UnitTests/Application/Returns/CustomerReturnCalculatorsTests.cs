// <copyright file="CustomerReturnCalculatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CreditNotes;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Returns.Summary;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class CustomerReturnCalculatorsTests
{
    [Fact]
    public void Days_NeverGoBelowZero()
    {
        Assert.Equal(10, ReturnEligibilityCalculator.DaysSince(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 11)));
        Assert.Equal(0, ReturnEligibilityCalculator.DaysSince(new DateOnly(2026, 1, 11), new DateOnly(2026, 1, 1)));
    }

    [Theory]
    [InlineData("defective", false, true)]
    [InlineData("wrong_item", false, true)]
    [InlineData("changed_mind", false, false)]
    [InlineData("custom", true, true)]
    public void ZeroFee_FollowsTheReasonAndTheDefectFlag(string reason, bool defect, bool expected) =>
        Assert.Equal(expected, ReturnEligibilityCalculator.IsZeroFee(reason, defect));

    [Fact]
    public void Fee_AppliesOnlyToAPositiveValueWithAFeeReason()
    {
        Assert.Equal((true, 10m, 10m, 90m), ReturnEligibilityCalculator.Fee(100m, zeroFee: false, 10m));
        Assert.Equal((true, 12.5m, 1.56m, 10.94m), ReturnEligibilityCalculator.Fee(12.5m, zeroFee: false, 12.5m));
        Assert.Equal((false, 0m, 0m, 100m), ReturnEligibilityCalculator.Fee(100m, zeroFee: true, 10m));
        Assert.Equal((false, 0m, 0m, 0m), ReturnEligibilityCalculator.Fee(0m, zeroFee: false, 10m));
        Assert.Equal(1.01m, ReturnEligibilityCalculator.Cents(1.005m));
        Assert.Equal(1.0001m, ReturnEligibilityCalculator.Fourth(1.00005m));
    }

    [Fact]
    public void Barcode_IsDeterministic()
    {
        Assert.Equal(ReturnBarcodes.For("CRMA-2026-0001"), ReturnBarcodes.For("CRMA-2026-0001"));
        Assert.StartsWith("RMA-BC-CRMA20260001-", ReturnBarcodes.For("CRMA-2026-0001"), StringComparison.Ordinal);
        Assert.NotEqual(ReturnBarcodes.For("CRMA-2026-0001"), ReturnBarcodes.For("CRMA-2026-0002"));
        Assert.Equal("TRK-CRMA-1", ReturnBarcodes.TrackingFor("CRMA-1"));
    }

    [Fact]
    public void Numbering_FollowsTheLastNumberOfTheSequence()
    {
        Assert.Equal("CRMA-2026-0001", ReturnsNumbering.Following("CRMA-2026-", []));
        Assert.Equal("CRMA-2026-0010", ReturnsNumbering.Following("CRMA-2026-", ["CRMA-2026-0002", "CRMA-2026-0009"]));
        Assert.Equal("CRMA-2026-0001", ReturnsNumbering.Following("CRMA-2026-", ["CRMA-2026-oops"]));
    }

    [Fact]
    public void CreditNote_BlocksTheVatOnlyOnACommercialReturnPastTheYear()
    {
        var defect = new ReturnReasonCode("broken", "Broken");
        defect.Set("Broken", isDefect: true, isActive: true);
        var line = new CustomerReturnLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 2m, 50m, 22m);

        Assert.True(CreditNoteFiscalCalculator.IsCommercial("changed_mind", null));
        Assert.False(CreditNoteFiscalCalculator.IsCommercial("broken", defect));
        Assert.False(CreditNoteFiscalCalculator.IsCommercial("unlisted", null));
        Assert.True(CreditNoteFiscalCalculator.OverOneYear(new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 2)));
        Assert.False(CreditNoteFiscalCalculator.OverOneYear(new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1)));

        var (taxed, taxedTotals) = CreditNoteFiscalCalculator.Compute([line], withoutRecovery: false, restockingFee: 10m);
        var (free, freeTotals) = CreditNoteFiscalCalculator.Compute([line], withoutRecovery: true, restockingFee: 0m);
        Assert.Equal((100m, 22m, null), (taxed[0].LineNet, taxed[0].LineVat, taxed[0].Natura));
        Assert.Equal((90m, 22m, 112m), (taxedTotals.Net, taxedTotals.Vat, taxedTotals.Gross));
        Assert.Equal((0m, "N2.2", 100m, 100m), (free[0].TaxRate, free[0].Natura, freeTotals.Net, freeTotals.Gross));
    }

    [Fact]
    public void SummaryPeriod_AcceptsOnlyOrderedDates()
    {
        var validator = new GetReturnsSummaryQueryValidator();

        Assert.True(validator.Validate(new GetReturnsSummaryQuery(null, null)).IsValid);
        Assert.True(validator.Validate(new GetReturnsSummaryQuery("2026-01-01", "2026-01-01")).IsValid);
        Assert.False(validator.Validate(new GetReturnsSummaryQuery("2026-02-01", "2026-01-01")).IsValid);
        Assert.False(validator.Validate(new GetReturnsSummaryQuery("01/01/2026", null)).IsValid);
        Assert.False(validator.Validate(new GetReturnsSummaryQuery(null, "soon")).IsValid);
    }

    [Fact]
    public void Errors_NameTheirFieldAndCode()
    {
        Assert.Equal(ReturnsErrors.CustomerReturnNotFound, ReturnsErrors.CustomerReturn().Code);
        Assert.Equal(("reason_code", "x"), (ReturnsErrors.UnknownReason("x").Field, ReturnsErrors.UnknownReason("x").Parameters!["code"]));
        Assert.Equal("invoice_id", ReturnsErrors.NoSource().Field);
        Assert.Equal("delivery_note_id", ReturnsErrors.DeliveryNoteUnknown().Field);
        Assert.Equal("sales_order_id", ReturnsErrors.SalesOrderMissing().Field);
        Assert.Equal(("requested_on", "30"), (ReturnsErrors.WindowPassed(30).Field, ReturnsErrors.WindowPassed(30).Parameters!["days"]));
        Assert.Equal("override_window", ReturnsErrors.OverrideRefused().Field);
        Assert.Equal("lines.2.invoice_item_id", ReturnsErrors.LineOutsideSource(2, "invoice_item_id").Field);
        Assert.Equal("lines.1.id", ReturnsErrors.LineOutsideReturn(1).Field);
        Assert.Equal(("lines", "Router"), (ReturnsErrors.ReceivedTooMuch("Router").Field, ReturnsErrors.ReceivedTooMuch("Router").Parameters!["line"]));
        Assert.Equal(("status", "requested"), (ReturnsErrors.Transition("requested", "received").Field, ReturnsErrors.Transition("requested", "received").Parameters!["from"]));
        Assert.Equal("warehouse_id", ReturnsErrors.NoWarehouse().Field);
        Assert.Equal("invoice_id", ReturnsErrors.CreditNoteNeedsInvoice().Field);
        Assert.Equal("customer_return_id", ReturnsErrors.CreditNoteDone().Field);
    }
}
