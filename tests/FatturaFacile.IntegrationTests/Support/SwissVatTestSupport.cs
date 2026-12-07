// <copyright file="SwissVatTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the Swiss VAT HTTP tests: the routes, a seeded tenant, shared tax codes and body builders.
/// </summary>
public static class SwissVatTestSupport
{
    /// <summary>
    /// The route of the Swiss VAT endpoints.
    /// </summary>
    public const string Root = "/api/v1/swiss-vat";

    /// <summary>
    /// The route of the configuration.
    /// </summary>
    public const string ConfigRoot = Root + "/config";

    /// <summary>
    /// The route of the flat rate sectors.
    /// </summary>
    public const string SectorsRoot = Root + "/sss-sectors";

    /// <summary>
    /// The route of the tax codes.
    /// </summary>
    public const string TaxCodesRoot = Root + "/tax-codes";

    /// <summary>
    /// The route of the input tax adjustments.
    /// </summary>
    public const string AdjustmentsRoot = Root + "/adjustments";

    /// <summary>
    /// Seeds a tenant with an owner (and its signed-in client), a read-only accountant and an accountant denied the module.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="label">A label for the tenant.</param>
    /// <returns>The world; dispose it to release the client.</returns>
    public static Task<SwissVatWorld> SeedSwissVatWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, label);
    }

    /// <summary>
    /// Adds a shared tax code (no tenant) straight to the database.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="code">The code.</param>
    /// <returns>The identifier of the tax code.</returns>
    public static Task<Guid> AddGlobalTaxCodeAsync(this ApiFactory factory, string code)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new SwissVatTaxCode(code);
            row.Revise(new SwissVatTaxCodeValues("Shared " + code, null, "standard", "none", 8.1m, "303", false, true, null, new DateOnly(2024, 1, 1), null, true));
            _ = ctx.Set<SwissVatTaxCode>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
    }

    /// <summary>
    /// Builds the body of a tax code.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="rate">The rate in percent.</param>
    /// <returns>The body.</returns>
    public static object TaxCodeBody(string code = "S81", decimal rate = 8.1m) => new
    {
        code,
        name = "Tax code " + code,
        rate_type = "standard",
        rate_percent = rate,
        afc_box = "303",
        effective_from = "2024-01-01",
    };

    /// <summary>
    /// Builds the body of an adjustment (the amount is worked out from the cost and rate: 1000 at 8.1% gives 81.00).
    /// </summary>
    /// <param name="description">The description.</param>
    /// <param name="date">The effective date.</param>
    /// <returns>The body.</returns>
    public static object AdjustmentBody(string description = "Laptop", string date = "2026-03-01") => new
    {
        adjustment_type = "autoconsumo",
        effective_date = date,
        description,
        original_cost_chf = 1000,
        original_vat_rate = 8.1,
    };

    /// <summary>
    /// Creates a tax code through the API.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The created tax code.</returns>
    public static Task<JsonElement> CreateTaxCodeAsync(this HttpClient client, object body) => client.CreateAsync(TaxCodesRoot, body);

    /// <summary>
    /// Creates an adjustment through the API.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The created adjustment.</returns>
    public static Task<JsonElement> CreateAdjustmentAsync(this HttpClient client, object body) => client.CreateAsync(AdjustmentsRoot, body);

    private static async Task<SwissVatWorld> SeedCoreAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var (tenant, owner, reader, denied) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var created = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var ownerUser = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: created.Id);
            var readerUser = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: created.Id);
            var deniedUser = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: created.Id);
            _ = await TestData.AddMembershipAsync(ctx, created.Id, ownerUser.Id, TenantRoles.Owner);
            _ = await TestData.AddMembershipAsync(ctx, created.Id, readerUser.Id, TenantRoles.AccountantReadonly);
            _ = await TestData.AddMembershipAsync(ctx, created.Id, deniedUser.Id, TenantRoles.Accountant, "deny:swiss_vat");
            return (created.Id, ownerUser.Email!, readerUser.Email!, deniedUser.Email!);
        });
        var client = await factory.CreateBearerClientAsync(owner);
        return new SwissVatWorld(tenant, owner, reader, denied, client);
    }
}
