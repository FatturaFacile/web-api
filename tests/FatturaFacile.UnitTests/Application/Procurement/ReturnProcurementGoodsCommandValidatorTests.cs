// <copyright file="ReturnProcurementGoodsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ReturnProcurementGoodsCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAMinimalReturn()
    {
        var errors = await Validate(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsAFullReturnOfAKnownReceipt()
    {
        var order = _harness.AddFulfilmentOrder();
        var receipt = _harness.AddPurchaseReceipt(order);
        var input = Valid() with
        {
            PurchaseReceiptId = receipt.Id,
            ReturnType = "replacement",
            Reason = new string('r', 255),
            Notes = new string('n', 2000),
            Lines = [new ReturnLineInput { PurchaseReceiptLineId = Guid.NewGuid(), QuantityReturned = 1.5m, UnitPrice = 0m, Reason = new string('x', 255) }],
        };

        var errors = await Validate(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("credit")]
    [InlineData("replacement")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Validate_AcceptsTheKnownReturnTypes(string? type)
    {
        var errors = await Validate(Valid() with { ReturnType = type });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownReturnType()
    {
        var errors = await Validate(Valid() with { ReturnType = "refund" });

        Assert.Equal(["The selected return type is invalid."], ValidationErrorReader.Of(errors, "return_type"));
    }

    [Fact]
    public async Task Validate_RequiresTheReturnDate()
    {
        var errors = await Validate(Valid() with { ReturnDate = null });

        Assert.Equal(["The return date field is required."], ValidationErrorReader.Of(errors, "return_date"));
    }

    [Fact]
    public async Task Validate_RejectsTextsThatAreTooLong()
    {
        var errors = await Validate(Valid() with { Reason = new string('r', 256), Notes = new string('n', 2001) });

        Assert.Equal(["The reason field must not be greater than 255 characters."], ValidationErrorReader.Of(errors, "reason"));
        Assert.Equal(["The notes field must not be greater than 2000 characters."], ValidationErrorReader.Of(errors, "notes"));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownReceipt()
    {
        var errors = await Validate(Valid() with { PurchaseReceiptId = Guid.NewGuid() });

        Assert.Equal(["The selected purchase receipt id is invalid."], errors["purchase_receipt_id"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Validate_RequiresAtLeastOneLine(bool absent)
    {
        var errors = await Validate(Valid() with { Lines = absent ? null : Array.Empty<ReturnLineInput>() });

        Assert.Equal(["The lines field is required."], ValidationErrorReader.Of(errors, "lines"));
    }

    [Fact]
    public async Task Validate_RequiresTheOrderLineWhenNoReceiptLineIsNamed()
    {
        var errors = await Validate(Valid() with { Lines = [new ReturnLineInput { QuantityReturned = 1m }] });

        Assert.Equal(
            ["The lines.0.purchase order line id field is required when lines.0.purchase receipt line id is not present."],
            ValidationErrorReader.Of(errors, "lines.0.purchase_order_line_id"));
    }

    [Fact]
    public async Task Validate_AcceptsALineNamingOnlyTheReceiptLine()
    {
        var errors = await Validate(Valid() with { Lines = [new ReturnLineInput { PurchaseReceiptLineId = Guid.NewGuid(), QuantityReturned = 1m }] });

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null, "The lines.0.quantity returned field is required.")]
    [InlineData("0", "The lines.0.quantity returned field must be greater than 0.")]
    [InlineData("-1", "The lines.0.quantity returned field must be greater than 0.")]
    [InlineData("1.00001", "The lines.0.quantity returned field must have 0-4 decimal places.")]
    public async Task Validate_RejectsAnInvalidQuantityReturned(string? quantity, string message)
    {
        var line = new ReturnLineInput { PurchaseOrderLineId = Guid.NewGuid(), QuantityReturned = quantity is null ? null : decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) };

        var errors = await Validate(Valid() with { Lines = [line] });

        Assert.Equal([message], ValidationErrorReader.Of(errors, "lines.0.quantity_returned"));
    }

    [Fact]
    public async Task Validate_RejectsAnInvalidUnitPriceAndLineReason()
    {
        var negative = new ReturnLineInput { PurchaseOrderLineId = Guid.NewGuid(), QuantityReturned = 1m, UnitPrice = -1m, Reason = new string('r', 256) };
        var precise = new ReturnLineInput { PurchaseOrderLineId = Guid.NewGuid(), QuantityReturned = 1m, UnitPrice = 1.00001m };

        var errors = await Validate(Valid() with { Lines = [negative, precise] });

        Assert.Equal(["The lines.0.unit price field must be at least 0."], ValidationErrorReader.Of(errors, "lines.0.unit_price"));
        Assert.Equal(["The lines.0.reason field must not be greater than 255 characters."], ValidationErrorReader.Of(errors, "lines.0.reason"));
        Assert.Equal(["The lines.1.unit price field must have 0-4 decimal places."], ValidationErrorReader.Of(errors, "lines.1.unit_price"));
    }

    private static ReturnInput Valid() => new()
    {
        ReturnDate = new DateOnly(2026, 12, 3),
        Lines = [new ReturnLineInput { PurchaseOrderLineId = Guid.NewGuid(), QuantityReturned = 1m }],
    };

    private Task<IReadOnlyDictionary<string, string[]>> Validate(ReturnInput input) =>
        _harness.ValidateAsync(new ReturnProcurementGoodsCommand(Guid.NewGuid(), input));
}
