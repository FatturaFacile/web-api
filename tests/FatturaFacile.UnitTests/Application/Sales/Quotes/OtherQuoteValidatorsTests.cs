// <copyright file="OtherQuoteValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class OtherQuoteValidatorsTests
{
    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 9];

    private readonly SalesHarness _sales = new();
    private readonly InMemoryRepository<Warehouse> _warehouses = new(new Warehouse("MAIN", "Main"));

    [Fact]
    public async Task Revise_WithoutFields_IsValid()
    {
        var result = await new ReviseQuoteCommandValidator(_sales.Products.Object).ValidateAsync(new ReviseQuoteCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Revise_ChecksTextsValidityAndLines()
    {
        var date = new DateOnly(2026, 6, 15);
        var command = new ReviseQuoteCommand(Guid.NewGuid())
        {
            Notes = Set<string?>(new string('n', Quote.NotesMaxLength + 1)),
            CustomText = Set<string?>(new string('c', Quote.CustomTextMaxLength + 1)),
            RevisionNotes = Set<string?>(new string('r', Quote.NotesMaxLength + 1)),
            Date = Set<DateOnly?>(date),
            ValidUntil = Set<DateOnly?>(date.AddDays(-1)),
            Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line(quantity: 0m)]),
        };

        var result = await new ReviseQuoteCommandValidator(_sales.Products.Object).ValidateAsync(command);

        Assert.Equal(["custom_text", "items.0.quantity", "notes", "revision_notes", "valid_until"], Fields(result));
    }

    [Fact]
    public async Task Revise_ItemsMustBeANonEmptyArrayWhenPresent()
    {
        var validator = new ReviseQuoteCommandValidator(_sales.Products.Object);

        var nullItems = await validator.ValidateAsync(new ReviseQuoteCommand(Guid.NewGuid()) { Items = Set<IReadOnlyList<QuoteLineInput>?>(null) });
        var empty = await validator.ValidateAsync(new ReviseQuoteCommand(Guid.NewGuid()) { Items = Set<IReadOnlyList<QuoteLineInput>?>([]) });
        var valid = await validator.ValidateAsync(new ReviseQuoteCommand(Guid.NewGuid())
        {
            Date = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            ValidUntil = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line()]),
        });
        var withoutDate = await validator.ValidateAsync(new ReviseQuoteCommand(Guid.NewGuid()) { ValidUntil = Set<DateOnly?>(new DateOnly(2020, 1, 1)) });

        Assert.Equal(["items"], Fields(nullItems));
        Assert.Equal(["items"], Fields(empty));
        Assert.True(valid.IsValid);
        Assert.True(withoutDate.IsValid);
    }

    [Fact]
    public async Task Sign_RequiresTheSignerAndAPngSignature()
    {
        var validator = new SignQuoteCommandValidator();
        var png = Convert.ToBase64String(PngBytes);

        var valid = await validator.ValidateAsync(new SignQuoteCommand(Guid.NewGuid(), "Jane", png));
        var missing = await validator.ValidateAsync(new SignQuoteCommand(Guid.NewGuid(), null, null));
        var invalid = await validator.ValidateAsync(new SignQuoteCommand(Guid.NewGuid(), new string('x', SignQuoteCommandValidator.SignedByMaxLength + 1), "bm90LWEtcG5n"));

        Assert.True(valid.IsValid);
        Assert.Equal(["signature_base64", "signed_by"], Fields(missing));
        Assert.Equal(["signature_base64", "signed_by"], Fields(invalid));
        Assert.Contains(invalid.Errors, e => string.Equals(e.ErrorMessage, "The signature must be a PNG image no larger than 512 KB.", StringComparison.Ordinal));
        Assert.Contains(missing.Errors, e => string.Equals(e.ErrorMessage, "The signed by field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeliveryNote_WithoutFields_IsValid()
    {
        var result = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), new QuoteDeliveryNoteRequest()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task DeliveryNote_AcceptsTheBoundaryValues()
    {
        var transport = new QuoteDeliveryNoteRequest(
            Lines: [0.0001m, 5m],
            WarehouseId: _warehouses.Items[0].Id,
            TransportReason: new string('a', 100),
            GoodsAppearance: new string('a', 100),
            PackagesCount: 1,
            GrossWeightKg: 99_999_999m,
            NetWeightKg: 0.001m,
            CarrierName: new string('a', 255),
            CarrierLicensePlate: new string('a', 30),
            DepartureTime: DateTime.UtcNow,
            ShippingTerms: new string('a', 100),
            TransportBy: "carrier",
            Courier: new string('a', 255),
            TrackingNumber: new string('a', 100),
            ShippingAddress: new string('a', 1000),
            ShowPrices: true,
            Notes: new string('a', 2000));

        var result = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), transport));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task DeliveryNote_WithAWarehouseOfAnotherTenant_IsRefusedOnTheWarehouse()
    {
        var result = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(
            new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), new QuoteDeliveryNoteRequest(WarehouseId: Guid.NewGuid())));

        Assert.Equal("warehouse_id", Assert.Single(result.Errors).PropertyName);
    }

    [Theory]
    [InlineData("sender")]
    [InlineData("recipient")]
    [InlineData("carrier")]
    public async Task DeliveryNote_AcceptsEveryTransportParty(string party)
    {
        var result = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(
            new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), new QuoteDeliveryNoteRequest(TransportBy: party)));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task DeliveryNote_ReportsEveryRuleViolation()
    {
        var tooLong = new string('x', 2001);
        var transport = new QuoteDeliveryNoteRequest(
            Lines: [0m, -1m, 1.00001m, 2m],
            TransportReason: tooLong,
            GoodsAppearance: tooLong,
            PackagesCount: 0,
            GrossWeightKg: 100_000_000m,
            NetWeightKg: -1m,
            CarrierName: tooLong,
            CarrierLicensePlate: tooLong,
            ShippingTerms: tooLong,
            TransportBy: "drone",
            Courier: tooLong,
            TrackingNumber: tooLong,
            ShippingAddress: tooLong,
            Notes: tooLong);

        var result = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), transport));

        Assert.Equal(
            [
                "carrier_license_plate",
                "carrier_name",
                "courier",
                "goods_appearance",
                "gross_weight_kg",
                "lines.0",
                "lines.1",
                "lines.2",
                "net_weight_kg",
                "notes",
                "packages_count",
                "shipping_address",
                "shipping_terms",
                "tracking_number",
                "transport_by",
                "transport_reason",
            ],
            Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0 field must be greater than 0.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.2 field must have 0-4 decimal places.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The gross weight kg field must not be greater than 99999999.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The net weight kg field must be at least 0.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The packages count field must be at least 1.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeliveryNote_WeightsAllowOnlyTheirDecimals()
    {
        var gross = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(
            new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), new QuoteDeliveryNoteRequest(GrossWeightKg: 1.234m)));
        var net = await new ConvertQuoteToDeliveryNoteCommandValidator(_warehouses).ValidateAsync(
            new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), new QuoteDeliveryNoteRequest(NetWeightKg: 1.2345m)));

        Assert.Equal(["gross_weight_kg"], Fields(gross));
        Assert.Equal(["net_weight_kg"], Fields(net));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
