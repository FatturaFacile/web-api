// <copyright file="RecordDropshipmentDeliveryCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordDropshipmentDeliveryCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyNotice() => Assert.Empty(await Validate(new DropshipDeliveryInput()));

    [Fact]
    public async Task Validate_AcceptsAFullNotice()
    {
        var delivery = new DropshipDeliveryInput
        {
            DeliveredAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
            DeliveryProofReference = new string('p', 190),
            SupplierShipmentReference = new string('s', 120),
            Lines = [new DropshipDeliveryLineInput { PurchaseOrderLineId = Guid.NewGuid(), QuantityDelivered = 0.00001m }],
        };

        Assert.Empty(await Validate(delivery));
    }

    [Fact]
    public async Task Validate_ChecksTheReferences()
    {
        var errors = await Validate(new DropshipDeliveryInput { DeliveryProofReference = new string('p', 191), SupplierShipmentReference = new string('s', 121) });

        Assert.Equal(["delivery_proof_reference", "supplier_shipment_reference"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RequiresTheLineAndAPositiveQuantity()
    {
        var delivery = new DropshipDeliveryInput
        {
            Lines = [new DropshipDeliveryLineInput(), new DropshipDeliveryLineInput { PurchaseOrderLineId = Guid.NewGuid(), QuantityDelivered = 0m }],
        };

        var errors = await Validate(delivery);

        Assert.Equal(["lines.0.purchase_order_line_id", "lines.0.quantity_delivered", "lines.1.quantity_delivered"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Contains("required", errors["lines.0.quantity_delivered"][0], StringComparison.Ordinal);
        Assert.Contains("greater than 0", errors["lines.1.quantity_delivered"][0], StringComparison.Ordinal);
    }

    private async Task<IReadOnlyDictionary<string, string[]>> Validate(DropshipDeliveryInput delivery) =>
        await _harness.ValidateAsync(new RecordDropshipmentDeliveryCommand(Guid.NewGuid(), delivery));
}
