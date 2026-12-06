// <copyright file="ReceiveProcurementGoodsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ReceiveProcurementGoodsCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAMinimalReceipt()
    {
        var errors = await Validate(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsAFullReceiptForAKnownWarehouse()
    {
        var warehouse = new Warehouse("W1", "Main");
        _harness.Repository<Warehouse>().Items.Add(warehouse);
        var input = Valid() with
        {
            WarehouseId = warehouse.Id,
            InspectionRequired = true,
            InspectionStatus = "conditional",
            Notes = new string('n', 2000),
            ReceiptNumber = string.Empty,
            Lines =
            [
                new ReceiptLineInput
                {
                    PurchaseOrderLineId = Guid.NewGuid(),
                    QuantityReceived = 5m,
                    QuantityAccepted = 4m,
                    QuantityRejected = 1m,
                    LotNumber = new string('l', 100),
                    SerialNumber = new string('s', 100),
                    RejectionReason = new string('r', 500),
                    SerialNumbers = ["A", "B"],
                },
            ],
        };

        var errors = await Validate(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("passed")]
    [InlineData("failed")]
    [InlineData("conditional")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Validate_AcceptsTheKnownInspectionStatuses(string? status)
    {
        var errors = await Validate(Valid() with { InspectionStatus = status });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownInspectionStatus()
    {
        var errors = await Validate(Valid() with { InspectionStatus = "maybe" });

        Assert.Equal(["The selected inspection status is invalid."], ValidationErrorReader.Of(errors, "inspection_status"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Validate_RequiresTheDeliveryNote(string? note)
    {
        var errors = await Validate(Valid() with { SupplierDeliveryNoteRef = note });

        Assert.Equal(["The supplier delivery note ref field is required."], ValidationErrorReader.Of(errors, "supplier_delivery_note_ref"));
    }

    [Fact]
    public async Task Validate_RejectsADeliveryNoteOfMoreThanOneHundredCharacters()
    {
        var errors = await Validate(Valid() with { SupplierDeliveryNoteRef = new string('d', 101) });

        Assert.Equal(["The supplier delivery note ref field must not be greater than 100 characters."], ValidationErrorReader.Of(errors, "supplier_delivery_note_ref"));
    }

    [Fact]
    public async Task Validate_RequiresTheReceivedDate()
    {
        var errors = await Validate(Valid() with { ReceivedDate = null });

        Assert.Equal(["The received date field is required."], ValidationErrorReader.Of(errors, "received_date"));
    }

    [Fact]
    public async Task Validate_ProhibitsAReceiptNumber()
    {
        var errors = await Validate(Valid() with { ReceiptNumber = "GR-1" });

        Assert.Equal(["The receipt number field is prohibited."], ValidationErrorReader.Of(errors, "receipt_number"));
    }

    [Fact]
    public async Task Validate_RejectsNotesOfMoreThanTwoThousandCharacters()
    {
        var errors = await Validate(Valid() with { Notes = new string('n', 2001) });

        Assert.Equal(["The notes field must not be greater than 2000 characters."], ValidationErrorReader.Of(errors, "notes"));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownWarehouse()
    {
        var errors = await Validate(Valid() with { WarehouseId = Guid.NewGuid() });

        Assert.Equal(["The selected warehouse id is invalid."], errors["warehouse_id"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Validate_RequiresAtLeastOneLine(bool absent)
    {
        var errors = await Validate(Valid() with { Lines = absent ? null : Array.Empty<ReceiptLineInput>() });

        Assert.Equal(["The lines field is required."], ValidationErrorReader.Of(errors, "lines"));
    }

    [Fact]
    public async Task Validate_ReportsTheRequiredFieldsOfALine()
    {
        var errors = await Validate(Valid() with { Lines = [new ReceiptLineInput()] });

        Assert.Equal(["lines.0.purchase_order_line_id", "lines.0.quantity_received"], ValidationErrorReader.Fields(errors));
        Assert.Equal(["The lines.0.purchase order line id field is required."], ValidationErrorReader.Of(errors, "lines.0.purchase_order_line_id"));
        Assert.Equal(["The lines.0.quantity received field is required."], ValidationErrorReader.Of(errors, "lines.0.quantity_received"));
    }

    [Fact]
    public async Task Validate_RejectsAQuantityReceivedThatIsNotPositive()
    {
        var errors = await Validate(Valid() with { Lines = [Line(received: 0m)] });

        Assert.Equal(["The lines.0.quantity received field must be greater than 0."], ValidationErrorReader.Of(errors, "lines.0.quantity_received"));
    }

    [Fact]
    public async Task Validate_RejectsQuantitiesWithMoreThanFourDecimals()
    {
        var errors = await Validate(Valid() with { Lines = [Line(received: 1.00001m, accepted: 1.00001m, rejected: 0.00001m)] });

        Assert.Equal(["The lines.0.quantity received field must have 0-4 decimal places."], ValidationErrorReader.Of(errors, "lines.0.quantity_received"));
        Assert.Equal(["The lines.0.quantity accepted field must have 0-4 decimal places."], ValidationErrorReader.Of(errors, "lines.0.quantity_accepted"));
        Assert.Equal(["The lines.0.quantity rejected field must have 0-4 decimal places."], ValidationErrorReader.Of(errors, "lines.0.quantity_rejected"));
    }

    [Fact]
    public async Task Validate_RejectsNegativeAcceptedAndRejectedQuantities()
    {
        var errors = await Validate(Valid() with { Lines = [Line(accepted: -1m, rejected: -2m)] });

        Assert.Equal(["The lines.0.quantity accepted field must be at least 0."], ValidationErrorReader.Of(errors, "lines.0.quantity_accepted"));
        Assert.Equal(["The lines.0.quantity rejected field must be at least 0."], ValidationErrorReader.Of(errors, "lines.0.quantity_rejected"));
    }

    [Fact]
    public async Task Validate_RejectsTextsThatAreTooLong()
    {
        var line = Line() with { LotNumber = new string('l', 101), SerialNumber = new string('s', 101), RejectionReason = new string('r', 501) };

        var errors = await Validate(Valid() with { Lines = [line] });

        Assert.Equal(["The lines.0.lot number field must not be greater than 100 characters."], ValidationErrorReader.Of(errors, "lines.0.lot_number"));
        Assert.Equal(["The lines.0.serial number field must not be greater than 100 characters."], ValidationErrorReader.Of(errors, "lines.0.serial_number"));
        Assert.Equal(["The lines.0.rejection reason field must not be greater than 500 characters."], ValidationErrorReader.Of(errors, "lines.0.rejection_reason"));
    }

    [Fact]
    public async Task Validate_RejectsDuplicateAndOverlongSerialNumbers()
    {
        var longSerial = new string('x', 101);
        var line = Line() with { SerialNumbers = ["A", "B", "A", longSerial, longSerial] };

        var errors = await Validate(Valid() with { Lines = [line] });

        Assert.Equal(["The lines.0.serial numbers.2 field has a duplicate value."], ValidationErrorReader.Of(errors, "lines.0.serial_numbers.2"));
        Assert.Equal(["The lines.0.serial numbers.3 field must not be greater than 100 characters."], ValidationErrorReader.Of(errors, "lines.0.serial_numbers.3"));
        Assert.Equal(2, ValidationErrorReader.Of(errors, "lines.0.serial_numbers.4").Length);
        Assert.Empty(ValidationErrorReader.Of(errors, "lines.0.serial_numbers.0"));
        Assert.Empty(ValidationErrorReader.Of(errors, "lines.0.serial_numbers.1"));
    }

    private static ReceiptInput Valid() => new()
    {
        SupplierDeliveryNoteRef = "DN-1",
        ReceivedDate = new DateOnly(2026, 12, 2),
        Lines = [Line()],
    };

    private static ReceiptLineInput Line(decimal received = 1m, decimal? accepted = null, decimal? rejected = null) =>
        new() { PurchaseOrderLineId = Guid.NewGuid(), QuantityReceived = received, QuantityAccepted = accepted, QuantityRejected = rejected };

    private Task<IReadOnlyDictionary<string, string[]>> Validate(ReceiptInput input) =>
        _harness.ValidateAsync(new ReceiveProcurementGoodsCommand(Guid.NewGuid(), input));
}
