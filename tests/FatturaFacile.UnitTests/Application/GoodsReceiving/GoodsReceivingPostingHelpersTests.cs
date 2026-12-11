// <copyright file="GoodsReceivingPostingHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.GoodsReceiving.Voucher;
using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.UnitTests.Application.GoodsReceiving;

public sealed class GoodsReceivingPostingHelpersTests
{
    [Fact]
    public void Build_WithoutTrackingMakesOneLineWithTheRejectedQuantity()
    {
        var bin = Guid.NewGuid();
        var line = NewLine(10m, 2m, bin);

        var built = Assert.Single(ProcurementLineBuilder.Build(line, []));

        Assert.Equal((line.PurchaseOrderLineId, 10m, 8m, 2m, null, bin, ProcurementLineBuilder.DockRejectionReason), (built.PurchaseOrderLineId, built.QuantityReceived, built.QuantityAccepted, built.QuantityRejected, built.LotNumber, built.WarehouseLocationId, built.RejectionReason));
        Assert.Empty(built.SerialNumbers!);
    }

    [Fact]
    public void Build_GroupsTheEntriesByLotAndLocation()
    {
        var bin = Guid.NewGuid();
        var other = Guid.NewGuid();
        var line = NewLine(10m, 1m, bin);
        IReadOnlyList<GoodsReceivingTracking> entries =
        [
            Entry(line, "L1", null, 3m, null),
            Entry(line, "L1", null, 2m, null),
            Entry(line, "L2", null, 4m, other),
        ];

        var built = ProcurementLineBuilder.Build(line, entries);

        Assert.Equal(2, built.Count);
        Assert.Equal(("L1", 5m, 6m, 1m, bin, ProcurementLineBuilder.DockRejectionReason), (built[0].LotNumber, built[0].QuantityAccepted, built[0].QuantityReceived, built[0].QuantityRejected, built[0].WarehouseLocationId, built[0].RejectionReason));
        Assert.Equal(("L2", 4m, 4m, 0m, other, null), (built[1].LotNumber, built[1].QuantityAccepted, built[1].QuantityReceived, built[1].QuantityRejected, built[1].WarehouseLocationId, built[1].RejectionReason));
    }

    [Fact]
    public void Build_KeepsTheSerialNumbersOfAGroupTogether()
    {
        var line = NewLine(2m, 0m);
        IReadOnlyList<GoodsReceivingTracking> entries = [Entry(line, null, "S1", 1m, null), Entry(line, null, "S2", 1m, null), Entry(line, null, string.Empty, 0m, null)];

        var built = Assert.Single(ProcurementLineBuilder.Build(line, entries));

        Assert.Equal(["S1", "S2"], built.SerialNumbers!);
        Assert.Equal((2m, null, null), (built.QuantityAccepted, built.LotNumber, built.RejectionReason));
    }

    [Fact]
    public void Warning_DescribesBlockedAndWarningLinesOnly()
    {
        var orderLine = Guid.NewGuid();
        var line = NewLine(10m, 0m);
        line.SetTolerance(ToleranceStatuses.OverToleranceBlocked, 12.345m, 5.5m, 2m, EnforcementModes.BlockRequireBuyerApproval, isFinalDelivery: false);

        var over = ToleranceWarningFactory.Of(line, orderLine);
        line.SetTolerance(ToleranceStatuses.UnderToleranceWarning, -8m, 5m, 2.555m, EnforcementModes.Warn, isFinalDelivery: true);
        var under = ToleranceWarningFactory.Of(line, orderLine);

        Assert.Equal((orderLine, 3, ToleranceStatuses.OverToleranceBlocked, 12.35m, 5.5m), (over.PurchaseOrderLineId, over.LineNumber, over.Status, over.VariancePct, over.AllowedPct));
        Assert.Equal((-8m, 2.56m), (under.VariancePct, under.AllowedPct));
        Assert.True(ToleranceWarningFactory.Warns(line));
        line.SetTolerance(ToleranceStatuses.ApprovedOverride, 1m, 5m, 5m, EnforcementModes.Warn, isFinalDelivery: false);
        Assert.False(ToleranceWarningFactory.Warns(line));
        Assert.Throws<ArgumentNullException>(() => ToleranceWarningFactory.Of(null!, orderLine));
        Assert.Throws<ArgumentNullException>(() => ToleranceWarningFactory.Warns(null!));
    }

    [Fact]
    public void Errors_CarryTheirCodesAndParameters()
    {
        var quality = GoodsReceivingErrors.QualityNotWaiting("passed");
        var quantity = GoodsReceivingErrors.InvalidResolutionQuantity(4.5m);
        var ncr = GoodsReceivingErrors.NcrExists("NCR-1");

        Assert.Equal(GoodsReceivingErrors.QualityNotPending, quality.Code);
        Assert.Equal(GoodsReceivingErrors.ResolutionQuantityInvalid, quantity.Code);
        Assert.Equal("4.5", quantity.Parameters["max"]);
        Assert.Equal(("NCR-1", GoodsReceivingErrors.NcrAlreadyRaised), (ncr.Parameters["number"], ncr.Code));
        Assert.Equal(GoodsReceivingErrors.DowngradeDestinationRequired, GoodsReceivingErrors.DowngradeNeedsDestination().Code);
        Assert.Equal(GoodsReceivingErrors.NcrQuantityInvalid, GoodsReceivingErrors.InvalidNcrQuantity(2m).Code);
        Assert.Equal(GoodsReceivingErrors.NoReceivingLocation, GoodsReceivingErrors.NoLocation().Code);
    }

    [Fact]
    public async Task Renderer_WritesAPdfWithEnglishFallbackLabels()
    {
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<FatturaFacile.Domain.ValueObjects.LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        var renderer = new GoodsReceiptVoucherRenderer(translator.Object);
        var voucher = new GoodsReceiptVoucherDto(
            "GRN-2026-0001",
            "posted",
            DateTime.UtcNow,
            "PO-1",
            new VoucherPartyDto(Guid.NewGuid(), "S-1", "Supplier"),
            null,
            "DDT-1",
            null,
            new DateOnly(2026, 6, 15),
            null,
            null,
            2,
            "intact",
            null,
            "Fragile",
            [new VoucherLineDto(1, "SKU", "Part", "PCE", 10m, 0m, 5m, 5m, 0m, 0m, "within_tolerance", "not_required", false, "B1", [new VoucherTrackingDto("L1", "S1", new DateOnly(2030, 1, 1), null, 5m, "B1")])]);

        var pdf = await renderer.RenderAsync(voucher, CancellationToken.None);

        Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4), StringComparison.Ordinal);
        Assert.Equal("GRN-2026-0001.pdf", GoodsReceiptVoucherRenderer.FileNameOf("GRN-2026-0001"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => renderer.RenderAsync(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => GoodsReceiptVoucherRenderer.FileNameOf(null!));
    }

    private static GoodsReceivingLine NewLine(decimal received, decimal rejected, Guid? destination = null)
    {
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 3);
        line.SetQuantities(Guid.NewGuid(), 100m, 0m, received, rejected, quarantine: false, "PCE");
        line.SetPlacement(destination, null);
        return line;
    }

    private static GoodsReceivingTracking Entry(GoodsReceivingLine line, string? lot, string? serial, decimal quantity, Guid? location)
    {
        var entry = new GoodsReceivingTracking(line.Id, quantity);
        entry.Describe(lot, serial, null, null, location);
        return entry;
    }
}
