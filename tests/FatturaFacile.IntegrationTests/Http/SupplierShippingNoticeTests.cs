// <copyright file="SupplierShippingNoticeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the shipping notices of the supplier portal.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierShippingNoticeTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal/asns";
    private const string Self = "/api/v1/supplier-self-service";
    private const string Sscc = "376123450000000018";

    /// <summary>A notice is drafted, submitted, looked up and received; other suppliers never reach it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notice_IsSubmittedAndReceived()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpAsn");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-A1");
        var outsider = await factory.AddSupplierAsync(world.Tenant, "SP-A2");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        using var stranger = await factory.SignInSupplierAsync(world, outsider);
        var line = await LineAsync(portal, order);

        using var foreign = await stranger.PostJsonAsync($"{Self}/asns", Body(order, line, 4m));
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        using var tooMuch = await portal.PostJsonAsync($"{Self}/asns", Body(order, line, 1000m));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        var asn = await CreateAsync(portal, Body(order, line, 4m));

        using var hidden = await client.GetAsync($"{Staff}/{asn}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        using var unreachable = await stranger.GetAsync($"{Self}/asns/{asn}");
        Assert.Equal(HttpStatusCode.NotFound, unreachable.StatusCode);
        Assert.Equal(0, (await DataAsync(stranger, $"{Self}/asns")).GetArrayLength());

        using var updated = await portal.PutJsonAsync($"{Self}/asns/{asn}", Body(order: null, line, 6m));
        _ = await updated.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var submitted = await portal.PostJsonAsync($"{Self}/asns/{asn}/submit", new { });
        Assert.Equal("SUBMITTED", (await submitted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        var workspace = await DataAsync(portal, $"{Self}/purchase-orders/{order}/workspace");
        Assert.Equal("6.0000", workspace.GetProperty("lines")[0].GetProperty("quantity_on_shipping_notices").GetString());
        Assert.Equal("4.0000", workspace.GetProperty("lines")[0].GetProperty("shippable_quantity").GetString());

        Assert.Equal(1, (await DataAsync(client, $"{Staff}?sscc={Sscc}&ddt=ddt-1")).GetArrayLength());
        var prefill = await DataAsync(client, $"{Staff}/lookup?code=00{Sscc}");
        Assert.True(prefill.GetProperty("receivable").GetBoolean());
        Assert.Equal("6.0000", prefill.GetProperty("lines")[0].GetProperty("quantity_expected").GetString());
        using var packing = await client.GetAsync($"{Staff}/{asn}/packing-list");
        Assert.Equal("application/pdf", packing.Content.Headers.ContentType?.MediaType);
        using var labels = await portal.GetAsync($"{Self}/asns/{asn}/sscc-labels");
        Assert.Equal("application/pdf", labels.Content.Headers.ContentType?.MediaType);

        using var started = await client.PostJsonAsync($"{Staff}/{asn}/start-receiving", new { });
        Assert.Equal("RECEIVING", (await started.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        using var tooLate = await portal.PostJsonAsync($"{Self}/asns/{asn}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLate.StatusCode);
        using var unknown = await client.PostJsonAsync($"{Staff}/{asn}/receipts", new { purchase_receipt_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A cancelled notice frees its delivery note number and logistic unit codes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notice_CancelledFreesItsCodes()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpAsnNo");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-A3");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        var line = await LineAsync(portal, order);

        var first = await CreateAsync(portal, Body(order, line, 2m));
        using var duplicate = await portal.PostJsonAsync($"{Self}/asns", Body(order, line, 2m));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var cancelled = await portal.PostJsonAsync($"{Self}/asns/{first}/cancel", new { reason = "Wrong truck" });
        Assert.Equal("CANCELLED", (await cancelled.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        _ = await CreateAsync(portal, Body(order, line, 2m));
    }

    private static object Body(Guid? order, Guid line, decimal quantity) => new
    {
        purchase_order_id = order,
        supplier_ddt_number = "DDT-1",
        ship_date = "2027-01-10",
        lines = new[] { new { purchase_order_line_id = line, quantity_shipped = quantity } },
        logistic_units = new[] { new { sscc = Sscc, unit_type = "pallet", lines = new[] { new { line_number = 1, quantity } } } },
    };

    private static async Task<Guid> LineAsync(HttpClient portal, Guid order)
    {
        JsonElement workspace = await DataAsync(portal, $"{Self}/purchase-orders/{order}/workspace");
        return workspace.GetProperty("lines")[0].GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateAsync(HttpClient portal, object body)
    {
        using var response = await portal.PostJsonAsync($"{Self}/asns", body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetGuid();
    }
}
