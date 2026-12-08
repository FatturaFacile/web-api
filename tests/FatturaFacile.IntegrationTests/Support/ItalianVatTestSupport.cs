// <copyright file="ItalianVatTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Routes, seeded tenants and body builders of the Italian VAT HTTP tests.
/// </summary>
public static class ItalianVatTestSupport
{
    /// <summary>The sectionals route.</summary>
    public const string SectionsRoot = "/api/v1/italian-vat/sections";

    /// <summary>The register lines route.</summary>
    public const string EntriesRoot = "/api/v1/italian-vat/register-entries";

    /// <summary>The registers route.</summary>
    public const string RegistersRoot = "/api/v1/italian-vat/registers";

    /// <summary>The prints route.</summary>
    public const string PrintsRoot = "/api/v1/italian-vat/register-prints";

    /// <summary>The corrispettivi bridge route.</summary>
    public const string BridgeRoute = "/api/v1/italian-vat/register-bridge/corrispettivi";

    /// <summary>Seeds a tenant with its users.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="label">A label for the tenant.</param>
    /// <returns>The world; dispose it to release the client.</returns>
    public static Task<ItalianVatWorld> SeedItalianVatWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, label);
    }

    /// <summary>Gets the identifier of a sectional, creating the standard ones on first use.</summary>
    /// <param name="client">The client.</param>
    /// <param name="code">The code.</param>
    /// <returns>The identifier.</returns>
    public static Task<string> SectionIdAsync(this HttpClient client, string code)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SectionIdCoreAsync(client, code);
    }

    /// <summary>Builds a register line of 22% VAT.</summary>
    /// <param name="sectionId">The sectional.</param>
    /// <param name="date">The date of registration.</param>
    /// <param name="taxable">The taxable amount.</param>
    /// <returns>The body.</returns>
    public static object EntryBody(string sectionId, string date = "2025-02-10", decimal taxable = 100m) => new
    {
        section_id = sectionId,
        entry_date = date,
        document_number = "FT-1",
        counterparty_name = "Bianchi Srl",
        taxable_amount = taxable,
        vat_rate = 22,
    };

    /// <summary>Records a register line through the API.</summary>
    /// <param name="client">The client.</param>
    /// <param name="sectionId">The sectional.</param>
    /// <param name="date">The date of registration.</param>
    /// <returns>The line.</returns>
    public static Task<JsonElement> RecordEntryAsync(this HttpClient client, string sectionId, string date = "2025-02-10") =>
        client.CreateAsync(EntriesRoot, EntryBody(sectionId, date));

    /// <summary>Prints a sectional definitively through the API.</summary>
    /// <param name="client">The client.</param>
    /// <param name="sectionId">The sectional.</param>
    /// <returns>The print of 2025 up to the end of March.</returns>
    public static Task<JsonElement> PrintAsync(this HttpClient client, string sectionId) =>
        client.CreateAsync($"{RegistersRoot}/{sectionId}/prints", new { year = 2025, period_to = "2025-03-31" });

    /// <summary>Seeds a closed day of corrispettivi.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="day">The day of February 2025.</param>
    /// <param name="rate">The VAT rate.</param>
    /// <param name="net">The net total.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddCorrispettivoAsync(this ApiFactory factory, Guid tenant, int day, decimal rate, decimal net)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new DailyCorrispettivo(new DateOnly(2025, 2, day), rate, string.Empty);
            row.AssignTenant(tenant);
            row.Close(net, Math.Round(net * rate / 100m, 2, MidpointRounding.AwayFromZero), 1, new DateTime(2025, 2, day, 20, 0, 0, DateTimeKind.Utc));
            _ = ctx.Set<DailyCorrispettivo>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
    }

    private static async Task<string> SectionIdCoreAsync(HttpClient client, string code)
    {
        var rows = await client.ReadDataAsync(SectionsRoot);
        return rows.EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), code, StringComparison.Ordinal)).Id();
    }

    private static async Task<ItalianVatWorld> SeedCoreAsync(ApiFactory factory, string label)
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
            _ = await TestData.AddMembershipAsync(ctx, created.Id, deniedUser.Id, TenantRoles.Accountant, "deny:italian_vat");
            return (created.Id, ownerUser.Email!, readerUser.Email!, deniedUser.Email!);
        });
        var client = await factory.CreateBearerClientAsync(owner);
        return new ItalianVatWorld(tenant, reader, denied, client);
    }
}
