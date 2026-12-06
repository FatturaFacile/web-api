// <copyright file="ConvertSalesOrderToDeliveryNoteCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.DeliveryNotes;

public sealed class ConvertSalesOrderToDeliveryNoteCommandValidatorTests
{
    private readonly Warehouse _warehouse = new("MAIN", "Main");
    private readonly ConvertSalesOrderToDeliveryNoteCommandValidator _validator;

    public ConvertSalesOrderToDeliveryNoteCommandValidatorTests()
    {
        _validator = new(new InMemoryRepository<Warehouse>(_warehouse));
    }

    [Fact]
    public async Task Validate_AnEmptyRequest_IsValid() =>
        Assert.True((await ValidateAsync(null, new DeliveryNoteTransport())).IsValid);

    [Fact]
    public async Task Validate_AFullValidRequest_IsValid()
    {
        var transport = new DeliveryNoteTransport(
            _warehouse.Id,
            "Vendita",
            "Scatole",
            2,
            12.5m,
            10.125m,
            "DHL",
            "AB123CD",
            DateTime.UtcNow,
            "EXW",
            "carrier",
            "DHL Express",
            "TRK-1",
            "Via Roma 1",
            ShowPrices: true,
            Notes: "Fragile");
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["a"] = 1m, ["b"] = 0.5m };

        Assert.True((await ValidateAsync(lines, transport)).IsValid);
    }

    [Fact]
    public async Task Validate_LinesThatAreNotPositiveOrHaveTooManyDecimals_AreReportedPerLine()
    {
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["zero"] = 0m, ["negative"] = -1m, ["precise"] = 1.00001m, ["fine"] = 1.0001m };

        var result = await ValidateAsync(lines, new DeliveryNoteTransport());

        Assert.Equal(["lines.zero", "lines.negative", "lines.precise"], result.Errors.Select(e => e.PropertyName));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.zero field must be greater than 0.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.precise field must have 0-4 decimal places.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheTransportRules_AreReportedOnTheirFields()
    {
        var transport = new DeliveryNoteTransport(
            TransportReason: new string('r', 101),
            GoodsAppearance: new string('g', 101),
            PackagesCount: 0,
            GrossWeightKg: 100_000_000m,
            NetWeightKg: -1m,
            CarrierName: new string('c', 256),
            CarrierLicensePlate: new string('p', 31),
            ShippingTerms: new string('s', 101),
            TransportBy: "drone",
            Courier: new string('k', 256),
            TrackingNumber: new string('t', 101),
            ShippingAddress: new string('a', 1001),
            Notes: new string('n', 2001));

        var result = await ValidateAsync(null, transport);

        var fields = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[]
        {
            "transport_reason", "goods_appearance", "packages_count", "gross_weight_kg", "net_weight_kg", "carrier_name",
            "carrier_license_plate", "shipping_terms", "transport_by", "courier", "tracking_number", "shipping_address", "notes",
        })
        {
            Assert.Contains(field, fields);
        }
    }

    [Fact]
    public async Task Validate_WeightsWithTooManyDecimals_AreRejected()
    {
        var result = await ValidateAsync(null, new DeliveryNoteTransport(GrossWeightKg: 1.001m, NetWeightKg: 1.0001m));

        Assert.Equal(["gross_weight_kg", "net_weight_kg"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Validate_AnnotatedMessages_NameTheLimit()
    {
        var result = await ValidateAsync(null, new DeliveryNoteTransport(PackagesCount: 0, GrossWeightKg: 100_000_000m, NetWeightKg: -1m, CarrierName: new string('c', 256)));

        var messages = result.Errors.ConvertAll(e => e.ErrorMessage);
        Assert.Contains("The carrier name field must not be greater than 255 characters.", messages);
        Assert.Contains("The gross weight kg field must not be greater than 99999999.", messages);
        Assert.Contains("The net weight kg field must be at least 0.", messages);
        Assert.Contains("The packages count field must be at least 1.", messages);
    }

    [Fact]
    public async Task Validate_AWarehouseOfAnotherTenant_IsReportedOnTheWarehouse()
    {
        var result = await ValidateAsync(null, new DeliveryNoteTransport(Guid.NewGuid()));

        Assert.Equal("warehouse_id", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public async Task Validate_AWarehouseOfTheTenant_IsValid() =>
        Assert.True((await ValidateAsync(null, new DeliveryNoteTransport(_warehouse.Id))).IsValid);

    [Fact]
    public void Rules_RejectNullArguments()
    {
        var context = new ValidationContext<ConvertSalesOrderToDeliveryNoteCommand>(new ConvertSalesOrderToDeliveryNoteCommand(Guid.NewGuid(), null, new DeliveryNoteTransport()));

        Assert.Throws<ArgumentNullException>(() => DeliveryNoteTransportRules.Validate(null!, context));
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteTransportRules.Validate<ConvertSalesOrderToDeliveryNoteCommand>(new DeliveryNoteTransport(), null!));
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteTransportRules.CheckQuantity<ConvertSalesOrderToDeliveryNoteCommand>(null!, "lines.0", 1m));
        Assert.Throws<ArgumentNullException>(() => DeliveryNoteTransportRules.CheckQuantity(context, null!, 1m));
    }

    private Task<ValidationResult> ValidateAsync(IReadOnlyDictionary<string, decimal>? lines, DeliveryNoteTransport transport) =>
        _validator.ValidateAsync(new ConvertSalesOrderToDeliveryNoteCommand(Guid.NewGuid(), lines, transport));
}
