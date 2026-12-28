// <copyright file="BondedWarehousesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers of the bonded warehouse tests.
/// </summary>
public static class BondedWarehousesTestSupport
{
    /// <summary>The module route.</summary>
    public const string Root = "/api/v1/bonded-warehouses";

    /// <summary>Seeds a warehouse and a product in the tenant.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The warehouse and the product.</returns>
    public static Task<(Guid Warehouse, Guid Product)> SeedBondedMasterDataAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var warehouse = new Warehouse($"BW-{suffix}", "Bonded warehouse");
            warehouse.AssignTenant(tenant);
            _ = context.Add(warehouse);
            var product = new CatalogProduct($"BP-{suffix}", "Bonded goods");
            product.AssignTenant(tenant);
            _ = context.Add(product);
            _ = await context.SaveChangesAsync();
            return (warehouse.Id, product.Id);
        });
    }

    /// <summary>The body of an authorization.</summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="code">The code.</param>
    /// <param name="regime">The regime.</param>
    /// <param name="ceiling">The guarantee ceiling.</param>
    /// <returns>The body.</returns>
    public static object AuthorizationBody(Guid warehouse, string code, string regime = "CDU_Private_7100", decimal ceiling = 10_000m) => new
    {
        warehouse_id = warehouse,
        authorization_code = code,
        customs_office_code = "IT279100",
        regime_type = regime,
        warehouse_subtype = "Private",
        cgu_max_ceiling_amount = ceiling,
        currency = "EUR",
        aeo_status = "None",
        valid_from = "2020-01-01",
    };

    /// <summary>The body of an entry of 10 pieces worth 1000 with 10% duty and 22% VAT.</summary>
    /// <param name="authorization">The authorization.</param>
    /// <param name="product">The product.</param>
    /// <param name="mrn">The MRN.</param>
    /// <param name="declaration">The declaration type.</param>
    /// <param name="entry">The entry date.</param>
    /// <returns>The body.</returns>
    public static object LotBody(Guid authorization, Guid product, string mrn, string declaration = "IM7", string entry = "2030-01-10") => new
    {
        authorization_id = authorization,
        mrn_number = mrn,
        declaration_type = declaration,
        entry_date = entry,
        product_id = product,
        taric_hs_code = "73181500",
        country_of_origin = "cn",
        initial_quantity = 10,
        initial_net_weight_kg = 100,
        customs_statistical_value = 1000,
        duty_rate_percent = 10,
        vat_rate_percent = 22,
    };

    /// <summary>Posts a body and returns the data of the 201 answer.</summary>
    /// <param name="client">The client.</param>
    /// <param name="url">The route.</param>
    /// <param name="body">The body.</param>
    /// <returns>The data.</returns>
    public static async Task<JsonElement> CreatedAsync(HttpClient client, string url, object body)
    {
        using var response = await client.PostJsonAsync(url, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Clone();
    }

    /// <summary>Reads the data of a successful GET.</summary>
    /// <param name="client">The client.</param>
    /// <param name="url">The route.</param>
    /// <returns>The data.</returns>
    public static async Task<JsonElement> ReadDataAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
