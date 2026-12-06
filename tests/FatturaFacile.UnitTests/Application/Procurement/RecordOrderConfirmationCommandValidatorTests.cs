// <copyright file="RecordOrderConfirmationCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordOrderConfirmationCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Limits_MatchTheContract() =>
        Assert.Equal((80, 2000, 255), (RecordOrderConfirmationCommandValidator.NumberMaxLength, RecordOrderConfirmationCommandValidator.NotesMaxLength, RecordOrderConfirmationCommandValidator.ReasonMaxLength));

    [Fact]
    public async Task Validate_AcceptsAMinimalConfirmation()
    {
        var errors = await Validate(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsAFullConfirmation()
    {
        var input = Valid() with
        {
            ConfirmedAt = "2026-12-02",
            ConfirmedDeliveryDate = "2026-12-20",
            Notes = new string('n', 2000),
            Lines =
            [
                new OrderConfirmationLineInput
                {
                    PurchaseOrderLineId = Guid.NewGuid(),
                    ConfirmedQuantity = 5.123456m,
                    ConfirmedUnitPrice = 0m,
                    ConfirmedDeliveryDate = "2026-12-21",
                    VarianceReason = new string('v', 255),
                },
            ],
        };

        var errors = await Validate(input);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_AcceptsALineThatChangesNothing()
    {
        var input = Valid() with { Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = Guid.NewGuid() }] };

        var errors = await Validate(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Validate_RequiresTheConfirmationNumber(string? number)
    {
        var errors = await Validate(Valid() with { ConfirmationNumber = number });

        Assert.Equal(["The confirmation number field is required."], ValidationErrorReader.Of(errors, "confirmation_number"));
    }

    [Fact]
    public async Task Validate_RejectsAConfirmationNumberOfMoreThanEightyCharacters()
    {
        var errors = await Validate(Valid() with { ConfirmationNumber = new string('c', 81) });

        Assert.Equal(["The confirmation number field must not be greater than 80 characters."], ValidationErrorReader.Of(errors, "confirmation_number"));
    }

    [Fact]
    public async Task Validate_RejectsDatesThatAreNotDates()
    {
        var errors = await Validate(Valid() with { ConfirmedAt = "yesterday-ish", ConfirmedDeliveryDate = "soon" });

        Assert.Equal(["confirmed_at", "confirmed_delivery_date"], ValidationErrorReader.Fields(errors));
        Assert.Equal(["The confirmed at field must be a valid date."], ValidationErrorReader.Of(errors, "confirmed_at"));
        Assert.Equal(["The confirmed delivery date field must be a valid date."], ValidationErrorReader.Of(errors, "confirmed_delivery_date"));
    }

    [Fact]
    public async Task Validate_RejectsNotesOfMoreThanTwoThousandCharacters()
    {
        var errors = await Validate(Valid() with { Notes = new string('n', 2001) });

        Assert.Equal(["The notes field must not be greater than 2000 characters."], ValidationErrorReader.Of(errors, "notes"));
    }

    [Fact]
    public async Task Validate_ReportsTheRulesOfEveryLineByPosition()
    {
        var input = Valid() with
        {
            Lines =
            [
                new OrderConfirmationLineInput { PurchaseOrderLineId = Guid.NewGuid() },
                new OrderConfirmationLineInput
                {
                    PurchaseOrderLineId = null,
                    ConfirmedQuantity = -1m,
                    ConfirmedUnitPrice = -0.5m,
                    ConfirmedDeliveryDate = "never",
                    VarianceReason = new string('v', 256),
                },
            ],
        };

        var errors = await Validate(input);

        Assert.Equal(
            [
                "lines.1.confirmed_delivery_date",
                "lines.1.confirmed_quantity",
                "lines.1.confirmed_unit_price",
                "lines.1.purchase_order_line_id",
                "lines.1.variance_reason",
            ],
            ValidationErrorReader.Fields(errors));
        Assert.Equal(["The lines.1.purchase order line id field is required."], ValidationErrorReader.Of(errors, "lines.1.purchase_order_line_id"));
        Assert.Equal(["The lines.1.confirmed quantity field must be at least 0."], ValidationErrorReader.Of(errors, "lines.1.confirmed_quantity"));
        Assert.Equal(["The lines.1.confirmed unit price field must be at least 0."], ValidationErrorReader.Of(errors, "lines.1.confirmed_unit_price"));
        Assert.Equal(["The lines.1.confirmed delivery date field must be a valid date."], ValidationErrorReader.Of(errors, "lines.1.confirmed_delivery_date"));
        Assert.Equal(["The lines.1.variance reason field must not be greater than 255 characters."], ValidationErrorReader.Of(errors, "lines.1.variance_reason"));
    }

    private static OrderConfirmationInput Valid() => new() { ConfirmationNumber = "SC-1" };

    private Task<IReadOnlyDictionary<string, string[]>> Validate(OrderConfirmationInput input) =>
        _harness.ValidateAsync(new RecordOrderConfirmationCommand(Guid.NewGuid(), input));
}
