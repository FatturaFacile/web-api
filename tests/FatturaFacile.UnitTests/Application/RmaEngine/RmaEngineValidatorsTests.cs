// <copyright file="RmaEngineValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Application.RmaEngine.Queue;

namespace FatturaFacile.UnitTests.Application.RmaEngine;

public sealed class RmaEngineValidatorsTests
{
    private static RmaAuthorizationLineInput ValidLine => new()
    {
        SourceLineId = Some<Guid?>(Guid.NewGuid()),
        RequestedQty = Some<decimal?>(1m),
        ReturnReasonCode = Some<string?>("defective"),
    };

    private static CreateRmaAuthorizationCommand ValidCreate => new()
    {
        CustomerId = Some<Guid?>(Guid.NewGuid()),
        ReturnChannel = Some<string?>("portal"),
        SourceType = Some<string?>("invoice"),
        SourceId = Some<Guid?>(Guid.NewGuid()),
        Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([ValidLine]),
    };

    [Fact]
    public void NewReturn_NeedsACustomerAChannelASourceAndLines()
    {
        var validator = new CreateRmaAuthorizationCommandValidator();

        Assert.True(validator.Validate(ValidCreate).IsValid);
        Assert.True(validator.Validate(ValidCreate with { SourceType = Some<string?>("sales_order"), LegalEntityId = Some<Guid?>(Guid.NewGuid()), Notes = Some<string?>("n"), OverrideWindow = Some<bool?>(true) }).IsValid);
        Assert.Equal(["customer_id", "lines", "return_channel", "source_id", "source_type"], Keys(validator.Validate(new CreateRmaAuthorizationCommand())));
        Assert.Equal(["return_channel", "source_type"], Keys(validator.Validate(ValidCreate with { ReturnChannel = Some<string?>("fax"), SourceType = Some<string?>("pos_sale") })));
        Assert.Equal(["notes"], Keys(validator.Validate(ValidCreate with { Notes = Some<string?>(new string('n', 2001)) })));
    }

    [Fact]
    public void ReturnLines_AreCheckedOneByOne()
    {
        var validator = new CreateRmaAuthorizationCommandValidator();

        Assert.Equal(["lines"], Keys(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>(null) })));
        Assert.Equal(["lines"], Keys(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([]) })));
        Assert.Equal(["lines"], Keys(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([.. Enumerable.Range(0, RmaAuthorizationLineRules.MaxLines + 1).Select(_ => ValidLine)]) })));
        Assert.Equal(["lines.0.lot_number", "lines.0.requested_qty", "lines.0.return_reason_code", "lines.0.serial_number", "lines.0.source_line_id"], Keys(validator.Validate(ValidCreate with
        {
            Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>(
            [
                new RmaAuthorizationLineInput { RequestedQty = Some<decimal?>(0m), ReturnReasonCode = Some<string?>("other"), LotNumber = Some<string?>(new string('l', 81)), SerialNumber = Some<string?>(new string('s', 81)) },
            ]),
        })));
        Assert.Equal(["lines.1.requested_qty"], Keys(validator.Validate(ValidCreate with
        {
            Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([ValidLine, ValidLine with { RequestedQty = Some<decimal?>(RmaAuthorizationLineRules.MaxQuantity + 1m) }]),
        })));
    }

    [Fact]
    public void ReturnPhotos_AreCheckedOneByOne()
    {
        var validator = new CreateRmaAuthorizationCommandValidator();
        var photo = new RmaPhotoInput { Path = Some<string?>("p/1.jpg"), Name = Some<string?>("front"), Kind = Some<string?>("customer") };

        Assert.True(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([ValidLine with { PhotoAttachments = Some<IReadOnlyList<RmaPhotoInput>?>([photo, photo with { Kind = default, Name = default }]) }]) }).IsValid);
        Assert.True(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([ValidLine with { PhotoAttachments = Some<IReadOnlyList<RmaPhotoInput>?>(null) }]) }).IsValid);
        Assert.Equal(["lines.0.photo_attachments"], Keys(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([ValidLine with { PhotoAttachments = Some<IReadOnlyList<RmaPhotoInput>?>([.. Enumerable.Range(0, RmaAuthorizationLineRules.MaxPhotos + 1).Select(_ => photo)]) }]) })));
        Assert.Equal(["lines.0.photo_attachments.0.kind", "lines.0.photo_attachments.0.name", "lines.0.photo_attachments.0.path"], Keys(validator.Validate(ValidCreate with
        {
            Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>(
            [
                ValidLine with { PhotoAttachments = Some<IReadOnlyList<RmaPhotoInput>?>([new RmaPhotoInput { Path = Some<string?>(new string('p', 301)), Name = Some<string?>(new string('n', 201)), Kind = Some<string?>("stranger") }]) },
            ]),
        })));
        Assert.Equal(["lines.0.photo_attachments.0.path"], Keys(validator.Validate(ValidCreate with { Lines = Some<IReadOnlyList<RmaAuthorizationLineInput>?>([ValidLine with { PhotoAttachments = Some<IReadOnlyList<RmaPhotoInput>?>([new RmaPhotoInput()]) }]) })));
    }

    [Fact]
    public void LineInput_BuildsTheRequestedLineWithItsPhotos()
    {
        var source = Guid.NewGuid();
        var line = ValidLine with
        {
            SourceLineId = Some<Guid?>(source),
            RequestedQty = default,
            LotNumber = Some<string?>("L-1"),
            SerialNumber = Some<string?>("SN-1"),
            PhotoAttachments = Some<IReadOnlyList<RmaPhotoInput>?>([new RmaPhotoInput { Path = Some<string?>("a.jpg"), Kind = Some<string?>("warehouse") }, new RmaPhotoInput()]),
        };

        var requested = line.ToRequested();

        Assert.Equal((source, 0m, "defective", "L-1", "SN-1"), (requested.SourceLineId, requested.RequestedQty, requested.ReasonCode, requested.LotNumber, requested.SerialNumber));
        Assert.Equal([new RmaPhoto("a.jpg", null, "warehouse"), new RmaPhoto(string.Empty, null, null)], requested.Photos);
        Assert.Empty(ValidLine.ToRequested().Photos);
    }

    [Fact]
    public void Approval_ChecksTheLinesTheCarrierAndTheReason()
    {
        var validator = new ApproveRmaAuthorizationCommandValidator();
        var line = new RmaApprovalLineInput { LineId = Some<Guid?>(Guid.NewGuid()), ApprovedQty = Some<decimal?>(1m) };

        Assert.True(validator.Validate(new ApproveRmaAuthorizationCommand()).IsValid);
        Assert.True(validator.Validate(new ApproveRmaAuthorizationCommand { Lines = Some<IReadOnlyList<RmaApprovalLineInput>?>([line]), CarrierCode = Some<string?>("brt"), GenerateLabel = Some<bool?>(false), WarehouseId = Some<Guid?>(Guid.NewGuid()), RejectionReason = Some<string?>("No") }).IsValid);
        Assert.Equal(["carrier_code", "rejection_reason"], Keys(validator.Validate(new ApproveRmaAuthorizationCommand { CarrierCode = Some<string?>("ups"), RejectionReason = Some<string?>(new string('r', 2001)) })));
        Assert.Equal(["lines"], Keys(validator.Validate(new ApproveRmaAuthorizationCommand { Lines = Some<IReadOnlyList<RmaApprovalLineInput>?>([.. Enumerable.Range(0, ApproveRmaAuthorizationCommandValidator.MaxLines + 1).Select(_ => line)]) })));
        Assert.Equal(["lines.0.approved_qty", "lines.0.line_id", "lines.1.approved_qty"], Keys(validator.Validate(new ApproveRmaAuthorizationCommand
        {
            Lines = Some<IReadOnlyList<RmaApprovalLineInput>?>([new RmaApprovalLineInput(), line with { ApprovedQty = Some<decimal?>(-1m) }]),
        })));
    }

    [Fact]
    public void Label_NeedsASupportedCarrier()
    {
        var validator = new GenerateRmaLabelCommandValidator();

        Assert.True(validator.Validate(new GenerateRmaLabelCommand { CarrierCode = Some<string?>("gls") }).IsValid);
        Assert.Equal(["carrier_code"], Keys(validator.Validate(new GenerateRmaLabelCommand())));
        Assert.Equal(["carrier_code"], Keys(validator.Validate(new GenerateRmaLabelCommand { CarrierCode = Some<string?>("ups") })));
    }

    [Fact]
    public void Policy_ChecksItsTermsAndRanges()
    {
        var validator = new UpsertRmaPolicyCommandValidator();
        var valid = new UpsertRmaPolicyCommand
        {
            FiscalCountry = Some<string?>("IT"),
            ReturnWindowDays = Some<int?>(30),
            WarrantyMonths = Some<int?>(24),
            RestockingFeePercent = Some<decimal?>(5m),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { LegalEntityId = Some<Guid?>(Guid.NewGuid()), DefaultCarrierCode = Some<string?>("dhl"), RequireLotMatch = Some<bool?>(false), IsActive = Some<bool?>(true), ReturnWindowDays = Some<int?>(0), RestockingFeePercent = Some<decimal?>(100m) }).IsValid);
        Assert.Equal(["fiscal_country", "restocking_fee_percent", "return_window_days", "warranty_months"], Keys(validator.Validate(new UpsertRmaPolicyCommand())));
        Assert.Equal(["default_carrier_code", "fiscal_country", "restocking_fee_percent", "return_window_days", "warranty_months"], Keys(validator.Validate(valid with
        {
            FiscalCountry = Some<string?>("DE"),
            DefaultCarrierCode = Some<string?>("ups"),
            ReturnWindowDays = Some<int?>(731),
            WarrantyMonths = Some<int?>(-1),
            RestockingFeePercent = Some<decimal?>(100.5m),
        })));
    }

    [Fact]
    public void Queue_ChecksEveryFilter()
    {
        var grid = new GridRequest();
        var listValidator = new ListRmaQueueQueryValidator();
        var summaryValidator = new GetRmaSummaryQueryValidator();
        var empty = new RmaQueueFilter(null, null, null, null, null, null, null, null, null, null, null, OldestFirst: false);
        var valid = new RmaQueueFilter("requested,approved", "in_transit", "pos", "dhl", "5", Guid.NewGuid().ToString(), "CH", Guid.NewGuid().ToString(), "acme", "2026-01-01", "2026-12-31", OldestFirst: true);
        var invalid = new RmaQueueFilter("gone", "later", "fax", "ups", "-5", "x", "DE", "y", new string('s', 101), "01/01/2026", "tomorrow", OldestFirst: false);

        Assert.True(listValidator.Validate(new ListRmaQueueQuery(grid, empty)).IsValid);
        Assert.True(listValidator.Validate(new ListRmaQueueQuery(grid, valid)).IsValid);
        Assert.True(summaryValidator.Validate(new GetRmaSummaryQuery(valid)).IsValid);
        Assert.Equal(["aging_days", "carrier_code", "channel", "customer_id", "fiscal_country", "from", "legal_entity_id", "search", "stage", "status", "to"], Keys(listValidator.Validate(new ListRmaQueueQuery(grid, invalid))));
        Assert.Equal(["aging_days", "carrier_code", "channel", "customer_id", "fiscal_country", "from", "legal_entity_id", "search", "to"], Keys(summaryValidator.Validate(new GetRmaSummaryQuery(invalid))));
        Assert.Equal(invalid with { Status = null, Stage = null }, invalid.WithoutStatus());
        Assert.True(RmaQueueFilter.TryDay("2026-02-03", out var day));
        Assert.Equal(new DateOnly(2026, 2, 3), day);
        Assert.False(RmaQueueFilter.TryDay("3/2/2026", out _));
    }

    [Fact]
    public void Sources_ChecksItsFilters()
    {
        var validator = new ListRmaSourcesQueryValidator();

        Assert.True(validator.Validate(new ListRmaSourcesQuery(null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListRmaSourcesQuery(Guid.NewGuid().ToString(), "sales_order", "INV", Guid.NewGuid().ToString())).IsValid);
        Assert.Equal(["CustomerId", "LegalEntityId", "Search", "Type"], Keys(validator.Validate(new ListRmaSourcesQuery("x", "pos_sale", new string('s', 101), "y"))));
    }

    [Fact]
    public void Rounding_IsHalfAwayFromZero()
    {
        Assert.Equal(1.2346m, RmaRounding.Fourth(1.23455m));
        Assert.Equal(1.24m, RmaRounding.Second(1.235m));
        Assert.Equal(90m, RmaRounding.Net(100m, 10m));
        Assert.Equal(33.3333m, RmaRounding.Net(33.3333m, 0m));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
