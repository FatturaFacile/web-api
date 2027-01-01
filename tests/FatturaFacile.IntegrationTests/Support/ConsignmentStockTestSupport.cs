// <copyright file="ConsignmentStockTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers of the consignment stock tests.
/// </summary>
public static class ConsignmentStockTestSupport
{
    /// <summary>The module route.</summary>
    public const string Root = "/api/v1/consignment-stock";

    /// <summary>Seeds a product costing 6 and selling at 10 with 22% tax.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The product.</returns>
    public static Task<Guid> SeedConsignmentProductAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var product = new CatalogProduct($"CS-{Guid.NewGuid().ToString("N")[..8]}", "Consigned goods");
            product.SetPricing(6m, 10m, 22m);
            product.AssignTenant(tenant);
            _ = context.Add(product);
            _ = await context.SaveChangesAsync();
            return product.Id;
        });
    }

    /// <summary>The contact of a seeded supplier.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="code">The supplier code.</param>
    /// <returns>The contact.</returns>
    public static Task<Guid> SupplierContactAsync(this ApiFactory factory, Guid tenant, string code)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var supplier = await context.Set<Supplier>().IgnoreQueryFilters().SingleAsync(s => s.TenantId == tenant && s.SupplierCode == code);
            return supplier.ContactId!.Value;
        });
    }

    /// <summary>Posts a body and returns the data of the 201 answer.</summary>
    /// <param name="client">The client.</param>
    /// <param name="url">The route.</param>
    /// <param name="body">The body.</param>
    /// <returns>The data.</returns>
    public static async Task<JsonElement> PostCreatedAsync(HttpClient client, string url, object body)
    {
        using var response = await client.PostJsonAsync(url, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Clone();
    }

    /// <summary>Reads the data of a successful GET.</summary>
    /// <param name="client">The client.</param>
    /// <param name="url">The route.</param>
    /// <returns>The data.</returns>
    public static async Task<JsonElement> DataAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
