// <copyright file="ConsignmentStockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.ConsignmentStock;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the consignment stock.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class ConsignmentStockTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Agreements = Root + "/agreements";

    /// <summary>Goods sent to a customer are tracked, invoiced on consumption, returned and restocked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Outbound_DispatchConsumeReturnAndReplenish()
    {
        var world = await factory.SeedInvoicingWorldAsync("ConsignOut");
        var customer = await factory.AddContactAsync(world.Tenant, "Consignee SA");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Depot");
        var product = await factory.SeedConsignmentProductAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var agreement = await PostCreatedAsync(client, Agreements, Agreement(customer, "outbound_at_customer", minimum: 2m, maximum: 10m));
        var agreementRoot = $"{Agreements}/{agreement.Id()}";

        var dispatch = await PostCreatedAsync(client, $"{agreementRoot}/dispatch", new
        {
            origin_warehouse_id = warehouse,
            lines = new[] { new { product_id = product, quantity = 10m } },
        });
        Assert.Equal(1, dispatch.GetProperty("lots").GetArrayLength());

        var declaration = new { mode = "direct", lines = new[] { new { product_id = product, consumed_qty = 9m } } };
        using var previewed = await client.PostJsonAsync($"{agreementRoot}/consumption/preview", declaration);
        var preview = (await previewed.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(90m, preview.GetProperty("total_net").GetDecimal());
        Assert.Equal(1, preview.GetProperty("replenishment_alerts").GetArrayLength());

        var posted = await PostCreatedAsync(client, $"{agreementRoot}/consumption", declaration);
        Assert.Equal("sales_invoice", posted.GetProperty("generated_document_type").GetString());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/declarations?agreement_id={agreement.Id()}")).GetArrayLength());

        var suggestions = await DataAsync(client, $"{Root}/replenishment-suggestions?agreement_id={agreement.Id()}");
        Assert.Equal(9m, suggestions[0].GetProperty("suggested_qty").GetDecimal());

        using var tooMuch = await client.PostJsonAsync($"{agreementRoot}/returns", Return(warehouse, product, 2m));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        _ = await PostCreatedAsync(client, $"{agreementRoot}/returns", Return(warehouse, product, 1m));

        var restock = await PostCreatedAsync(client, $"{agreementRoot}/replenish", new
        {
            origin_warehouse_id = warehouse,
            lines = new[] { new { product_id = product, quantity = 5m } },
        });
        Assert.NotEqual(JsonValueKind.Null, restock.GetProperty("delivery_note_id").ValueKind);

        Assert.Equal(2, (await DataAsync(client, $"{Root}/lots?agreement_id={agreement.Id()}&direction=outbound_at_customer")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/lots?agreement_id={agreement.Id()}&traffic_light=green")).GetArrayLength());
        Assert.Equal(4, (await DataAsync(client, $"{Root}/register?agreement_id={agreement.Id()}")).GetArrayLength());
        var dashboard = await DataAsync(client, $"{Root}/dashboard");
        Assert.Equal(30m, dashboard.GetProperty("our_stock_at_third_parties_value").GetDecimal());
        var valuation = await DataAsync(client, $"{Root}/valuation");
        Assert.Equal("CONSIGNMENT.LEGAL.", valuation.GetProperty("legal_basis_note_key").GetString()![..18]);

        using var csv = await client.GetAtAsync($"{Root}/register/export");
        Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
        Assert.Contains("entry_number", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        using var pdf = await client.GetAtAsync($"{Root}/register/export?format=pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        using var badFormat = await client.GetAtAsync($"{Root}/register/export?format=xml");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);

        using var delete = await client.DeleteAsync(new Uri(agreementRoot, UriKind.Relative));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
        using var redirect = await client.PutJsonAsync(agreementRoot, new { direction = "inbound_from_supplier" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, redirect.StatusCode);
        using var terminate = await client.PutJsonAsync(agreementRoot, new { status = "terminated" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, terminate.StatusCode);
    }

    /// <summary>Supplier goods past the Italian deadline are turned into a purchase order, by hand or by the daily run.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbound_ExpiredLotsBecomePurchaseOrders()
    {
        var world = await factory.SeedInvoicingWorldAsync("ConsignIn");
        _ = await factory.AddSupplierAsync(world.Tenant, "CS-SUP", "Supplier of goods");
        var contact = await factory.SupplierContactAsync(world.Tenant, "CS-SUP");
        var product = await factory.SeedConsignmentProductAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await PostCreatedAsync(client, Agreements, Agreement(contact, "inbound_from_supplier"));
        var agreementRoot = $"{Agreements}/{agreement.Id()}";
        var delivery = new
        {
            supplier_ddt_number = "SUP-1",
            delivery_date = "2020-01-01",
            lines = new[] { new { product_id = product, quantity = 4m } },
        };
        var lot = (await PostCreatedAsync(client, $"{agreementRoot}/dispatch", delivery)).GetProperty("lots")[0];

        var shelf = await PostCreatedAsync(client, $"{agreementRoot}/consumption", new
        {
            mode = "shelf_difference",
            lines = new[] { new { product_id = product, counted_remaining_qty = 3m } },
        });
        Assert.Equal("purchase_order", shelf.GetProperty("generated_document_type").GetString());

        var forced = await PostCreatedAsync(client, $"{Root}/lots/{lot.Id()}/force-invoice", new { });
        Assert.Equal("purchase_order", forced.GetProperty("generated_document_type").GetString());
        using var again = await client.PostJsonAsync($"{Root}/lots/{lot.Id()}/force-invoice", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);

        _ = await PostCreatedAsync(client, $"{agreementRoot}/dispatch", delivery);
        var runner = factory.Services.GetRequiredService<ConsignmentDeadlineRunner>();
        Assert.True(await runner.RunAsync(CancellationToken.None) >= 1);
        var declarations = await DataAsync(client, $"{Root}/declarations?agreement_id={agreement.Id()}&declaration_type=expiry_auto_invoice");
        Assert.True(declarations.GetArrayLength() >= 1);

        var restock = await PostCreatedAsync(client, $"{agreementRoot}/replenish", new { lines = new[] { new { product_id = product, quantity = 2m } } });
        Assert.NotEqual(JsonValueKind.Null, restock.GetProperty("purchase_order_id").ValueKind);
    }

    /// <summary>Wrong bodies are refused, readers cannot write and companies are isolated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Agreements_ValidationRolesAndTenantIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("ConsignRulesA");
        var other = await factory.SeedInvoicingWorldAsync("ConsignRulesB");
        var customer = await factory.AddContactAsync(world.Tenant, "Consignee SA", ContactTypes.Customer);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var body = Agreement(customer, "outbound_at_customer");
        var id = (await PostCreatedAsync(client, Agreements, body)).Id();

        using var empty = await client.PostJsonAsync(Agreements, new { });
        using var badThresholds = await client.PostJsonAsync(Agreements, Agreement(customer, "outbound_at_customer", minimum: 5m, maximum: 1m));
        using var readOnly = await reader.PostJsonAsync(Agreements, body);
        using var foreign = await stranger.GetAtAsync($"{Agreements}/{id}");
        using var noWarehouse = await client.PostJsonAsync($"{Agreements}/{id}/dispatch", new { lines = new[] { new { product_id = customer, quantity = 1m } } });
        using var noLines = await client.PostJsonAsync($"{Agreements}/{id}/consumption", new { mode = "direct" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badThresholds.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.Equal(0, (await DataAsync(stranger, Agreements)).GetArrayLength());
        using var delete = await client.DeleteAsync(new Uri($"{Agreements}/{id}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
    }

    private static object Agreement(Guid partner, string direction, decimal? minimum = null, decimal? maximum = null) => new
    {
        partner_id = partner,
        direction,
        agreement_type = "consignment_call_off_stock",
        fiscal_jurisdiction = "IT_EU",
        min_stock_threshold = minimum,
        max_stock_threshold = maximum,
    };

    private static object Return(Guid warehouse, Guid product, decimal quantity) => new
    {
        destination_warehouse_id = warehouse,
        lines = new[] { new { product_id = product, quantity } },
    };
}
