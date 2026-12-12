// <copyright file="RmaEngineInspectionValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Analytics;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Inspection;
using FatturaFacile.Application.RmaEngine.Photos;
using FatturaFacile.Application.RmaEngine.Settlement;

namespace FatturaFacile.UnitTests.Application.RmaEngine;

public sealed class RmaEngineInspectionValidatorsTests
{
    private static RmaInspectionLineInput ValidInspectionLine => new() { LineId = Some<Guid?>(Guid.NewGuid()) };

    private static RmaSettlementLineInput ValidResolution => new()
    {
        LineId = Some<Guid?>(Guid.NewGuid()),
        FinancialResolution = Some<string?>("credit_note_refund"),
    };

    [Fact]
    public void ReceiveInspect_AcceptsAnEmptyBodyAndEveryField()
    {
        var validator = new ReceiveInspectRmaCommandValidator();
        var full = new ReceiveInspectRmaCommand
        {
            Source = Some<string?>("wms"),
            WarehouseId = Some<Guid?>(Guid.NewGuid()),
            Lines = Some<IReadOnlyList<RmaInspectionLineInput>?>(
            [
                new RmaInspectionLineInput
                {
                    LineId = Some<Guid?>(Guid.NewGuid()),
                    ReceivedQty = Some<decimal?>(1.5m),
                    Disposition = Some<string?>("return_to_supplier"),
                    SupplierId = Some<Guid?>(Guid.NewGuid()),
                    WarehouseId = Some<Guid?>(Guid.NewGuid()),
                    Notes = Some<string?>("Box cracked"),
                    Photos = Some<IReadOnlyList<RmaPhotoInput>?>([new RmaPhotoInput { Path = Some<string?>("rma/t/p.jpg"), Kind = Some<string?>("warehouse") }]),
                },
            ]),
        };

        Assert.True(validator.Validate(new ReceiveInspectRmaCommand()).IsValid);
        Assert.True(validator.Validate(full).IsValid);
    }

    [Fact]
    public void ReceiveInspect_RefusesBadLinesAndBadChannels()
    {
        var validator = new ReceiveInspectRmaCommandValidator();
        var bad = new ReceiveInspectRmaCommand
        {
            Source = Some<string?>("fax"),
            Lines = Some<IReadOnlyList<RmaInspectionLineInput>?>(
            [
                new RmaInspectionLineInput
                {
                    ReceivedQty = Some<decimal?>(-1m),
                    Disposition = Some<string?>("burn"),
                    Notes = Some<string?>(new string('n', 2001)),
                    Photos = Some<IReadOnlyList<RmaPhotoInput>?>([new RmaPhotoInput { Kind = Some<string?>("alien") }]),
                },
            ]),
        };
        var tooMany = new ReceiveInspectRmaCommand { Lines = Some<IReadOnlyList<RmaInspectionLineInput>?>([.. Enumerable.Repeat(ValidInspectionLine, 201)]) };

        Assert.Equal(
            ["lines.0.disposition", "lines.0.line_id", "lines.0.notes", "lines.0.photos.0.kind", "lines.0.photos.0.path", "lines.0.received_qty", "source"],
            Keys(validator.Validate(bad)));
        Assert.Equal(["lines"], Keys(validator.Validate(tooMany)));
    }

    [Fact]
    public void Settlement_ChecksTheResolutionsOfThePreviewAndOfTheSettlement()
    {
        var preview = new PreviewRmaSettlementQueryValidator();
        var settle = new SettleRmaCommandValidator();
        var full = new SettleRmaCommand
        {
            Resolutions = Some<IReadOnlyList<RmaSettlementLineInput>?>([ValidResolution with { RestockingFeePercent = Some<decimal?>(10m), ReplacementProductId = Some<Guid?>(Guid.NewGuid()) }]),
            IssueCreditNoteNow = Some<bool?>(false),
            RefundMethod = Some<string?>("bank_transfer"),
            RefundIban = Some<string?>("CH9300762011623852957"),
        };
        var bad = new SettleRmaCommand
        {
            Resolutions = Some<IReadOnlyList<RmaSettlementLineInput>?>([new RmaSettlementLineInput { FinancialResolution = Some<string?>("gift"), RestockingFeePercent = Some<decimal?>(101m) }]),
            RefundMethod = Some<string?>("cash"),
            RefundIban = Some<string?>(new string('i', 35)),
        };
        var tooMany = new PreviewRmaSettlementQuery { Resolutions = Some<IReadOnlyList<RmaSettlementLineInput>?>([.. Enumerable.Repeat(ValidResolution, 201)]) };

        Assert.True(settle.Validate(new SettleRmaCommand()).IsValid);
        Assert.True(settle.Validate(full).IsValid);
        Assert.True(preview.Validate(new PreviewRmaSettlementQuery()).IsValid);
        Assert.Equal(
            ["refund_iban", "refund_method", "resolutions.0.financial_resolution", "resolutions.0.line_id", "resolutions.0.restocking_fee_percent"],
            Keys(settle.Validate(bad)));
        Assert.Equal(["resolutions"], Keys(preview.Validate(tooMany)));
        Assert.Equal(["resolutions"], Keys(settle.Validate(new SettleRmaCommand { Resolutions = tooMany.Resolutions })));
    }

    [Fact]
    public void Photos_AcceptOnlySmallImagesInSmallNumbers()
    {
        var validator = new StoreRmaPhotosCommandValidator();
        var png = new RmaPhotoUpload("a.png", "image/png", new byte[] { 1, 2, 3 });

        Assert.True(validator.Validate(new StoreRmaPhotosCommand { Photos = [png], Kind = Some<string?>("warehouse") }).IsValid);
        Assert.Equal(["photos"], Keys(validator.Validate(new StoreRmaPhotosCommand())));
        Assert.Equal(["photos"], Keys(validator.Validate(new StoreRmaPhotosCommand { Photos = [.. Enumerable.Repeat(png, 11)] })));
        Assert.Equal(["kind"], Keys(validator.Validate(new StoreRmaPhotosCommand { Photos = [png], Kind = Some<string?>("alien") })));
        Assert.Equal(["photos.0", "photos.1"], Keys(validator.Validate(new StoreRmaPhotosCommand
        {
            Photos = [new RmaPhotoUpload("a.txt", "text/plain", new byte[] { 1 }), new RmaPhotoUpload("big.jpg", "image/jpeg", new byte[(RmaPhotoUpload.MaxKilobytes * 1024) + 1])],
        })));
    }

    [Fact]
    public void PhotoUpload_MapsImageTypesToExtensionsAndBack()
    {
        Assert.Equal(["jpg", "png", "gif", "webp"], new[] { "image/jpeg", "IMAGE/PNG", "image/gif", "image/webp" }.Select(RmaPhotoUpload.ExtensionOf));
        Assert.Null(RmaPhotoUpload.ExtensionOf("application/pdf"));
        Assert.Null(RmaPhotoUpload.ExtensionOf(null));
        Assert.Equal(["image/jpeg", "image/png", "application/octet-stream"], new[] { "jpg", "PNG", "exe" }.Select(RmaPhotoUpload.ContentTypeOf));
    }

    [Fact]
    public void ReturnRates_RefuseBadFilters()
    {
        var validator = new GetRmaReturnRatesQueryValidator();
        var good = new GetRmaReturnRatesQuery("2026-01-01", "2026-12-31", Guid.NewGuid().ToString(), "portal", Guid.NewGuid().ToString(), Guid.NewGuid().ToString());

        Assert.True(validator.Validate(new GetRmaReturnRatesQuery(null, null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(good).IsValid);
        Assert.Equal(
            ["channel", "from", "legal_entity_id", "product_id", "supplier_id", "to"],
            Keys(validator.Validate(new GetRmaReturnRatesQuery("01/01/2026", "tomorrow", "x", "fax", "y", "z"))));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
