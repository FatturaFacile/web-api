// <copyright file="DropshipDdtBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipDdtBuilderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Build_WritesTheHeaderTheOriginAndTheDestination()
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH");
        tenant.SetFiscalIdentifiers("FC-1", "CHE-1", null);
        var document = Build(tenant, new DropshipTransportInput(), configure: d => d.DescribeRecipient("5", "RM", "+39", null, "Ring twice"));

        Assert.Equal(("dropship_ddt", "DRO-2026-0001", "2026-12-02"), (document.GetProperty("document_type").GetString(), document.GetProperty("number").GetString(), document.GetProperty("issued_on").GetString()));
        var sender = document.GetProperty("sender");
        Assert.Equal(("Acme SA", "CH", "CHE-1", "FC-1"), (sender.GetProperty("name").GetString(), sender.GetProperty("country_code").GetString(), sender.GetProperty("vat_number").GetString(), sender.GetProperty("fiscal_code").GetString()));
        var origin = document.GetProperty("origin");
        Assert.Equal("Acme", origin.GetProperty("supplier_name").GetString());
        var destination = document.GetProperty("destination");
        Assert.Equal(("Final Customer", "Via Roma 5", "Rome", "IT", "Ring twice"), (destination.GetProperty("name").GetString(), destination.GetProperty("street").GetString(), destination.GetProperty("city").GetString(), destination.GetProperty("country_code").GetString(), destination.GetProperty("delivery_notes").GetString()));
    }

    [Fact]
    public void Build_ListsTheLinesInBothUnits()
    {
        var document = Build(null, new DropshipTransportInput());

        var row = Assert.Single(document.GetProperty("lines").EnumerateArray());
        Assert.Equal((1, "10.0000", "PCE", "10.0000", "PCE"), (row.GetProperty("line_number").GetInt32(), row.GetProperty("quantity").GetString(), row.GetProperty("uom").GetString(), row.GetProperty("quantity_base").GetString(), row.GetProperty("base_uom").GetString()));
    }

    [Fact]
    public void Build_WithoutATenantOrASupplierWritesNulls()
    {
        var document = Build(null, new DropshipTransportInput(), withSupplier: false);

        Assert.Equal(JsonValueKind.Null, document.GetProperty("sender").GetProperty("name").ValueKind);
        Assert.Equal(JsonValueKind.Null, document.GetProperty("sender").GetProperty("country_code").ValueKind);
        Assert.Equal(JsonValueKind.Null, document.GetProperty("origin").GetProperty("supplier_name").ValueKind);
    }

    [Fact]
    public void Build_TheSenderFallsBackToTheTradeNameWithoutALegalName()
    {
        var tenant = new Tenant("Trade Name", "Legal Name", "CH");
        typeof(Tenant).GetProperty(nameof(Tenant.LegalName))!.SetValue(tenant, " ");

        var document = Build(tenant, new DropshipTransportInput());

        Assert.Equal("Trade Name", document.GetProperty("sender").GetProperty("name").GetString());
    }

    [Fact]
    public void Build_WritesOnlyTheTransportDetailsThatWereGiven()
    {
        var empty = Build(null, new DropshipTransportInput()).GetProperty("transport");
        var full = Build(null, new DropshipTransportInput { Carrier = "DHL", TrackingNumber = "T-1", Packages = 2, GrossWeight = 12.5m, TransportBy = "supplier", ShipmentDate = new DateOnly(2026, 12, 3) }).GetProperty("transport");

        Assert.Empty(empty.EnumerateObject());
        Assert.Equal(("DHL", "T-1", 2, 12.5m, "supplier", "2026-12-03"), (full.GetProperty("carrier").GetString(), full.GetProperty("tracking_number").GetString(), full.GetProperty("packages").GetInt32(), full.GetProperty("gross_weight").GetDecimal(), full.GetProperty("transport_by").GetString(), full.GetProperty("shipment_date").GetString()));
    }

    [Fact]
    public void Build_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => DropshipDdtBuilder.Build(null!, new DropshipTransportInput()));
        var (dropship, order, line) = _harness.AddDropshipment();
        var source = new DropshipDdtSource("N", new DateOnly(2026, 12, 2), null, order, null, dropship, [line]);
        Assert.Throws<ArgumentNullException>(() => DropshipDdtBuilder.Build(source, null!));
    }

    private JsonElement Build(Tenant? tenant, DropshipTransportInput transport, bool withSupplier = true, Action<PurchaseOrderDropship>? configure = null)
    {
        var (dropship, order, line) = _harness.AddDropshipment();
        configure?.Invoke(dropship);
        var supplier = withSupplier ? _harness.Repository<Supplier>().Items.Single(s => s.Id == order.SupplierId) : null;
        var source = new DropshipDdtSource("DRO-2026-0001", new DateOnly(2026, 12, 2), tenant, order, supplier, dropship, [line]);
        return JsonElement.Parse(DropshipDdtBuilder.Build(source, transport));
    }
}
