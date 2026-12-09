// <copyright file="PayablesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the supplier payables of a tenant and reads the payables endpoints.
/// </summary>
public static class PayablesTestSupport
{
    public const string Root = "/api/v1/accounting/payables";

    public static Task<PayablesWorld> SeedPayablesWorldAsync(this ApiFactory factory, string label, int invoices = 2)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedPayablesWorldCoreAsync(factory, label, invoices);
    }

    public static Task<HttpResponseMessage> PostEmptyAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(path, new { });
    }

    public static Task<JsonElement> ListPayablesAsync(this HttpClient client, string query = "")
    {
        ArgumentNullException.ThrowIfNull(client);
        return ReadDataAsync(client, Root + "/items" + query);
    }

    public static async Task<string> FirstPayableIdAsync(this HttpClient client) =>
        (await client.ListPayablesAsync()).EnumerateArray().First().Id();

    public static async Task<JsonElement> ReadDataAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    public static Task<HttpResponseMessage> CreateBatchAsync(this HttpClient client, IEnumerable<string> itemIds, IEnumerable<string>? setOffIds = null, string cutoff = "2030-01-01", Guid? bank = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(Root + "/batches", new
        {
            cutoff_date = cutoff,
            prioritize_skonto = false,
            currency = "EUR",
            item_ids = itemIds.ToArray(),
            set_off_ids = (setOffIds ?? []).ToArray(),
            bank_account_id = bank,
        });
    }

    public static Task<string> CreateBatchIdAsync(this HttpClient client, IEnumerable<string>? itemIds = null, Guid? bank = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateBatchIdCoreAsync(client, itemIds, bank);
    }

    private static async Task<string> CreateBatchIdCoreAsync(HttpClient client, IEnumerable<string>? itemIds, Guid? bank)
    {
        var ids = itemIds ?? (await client.ListPayablesAsync("?document_type=xml_invoice")).EnumerateArray().Select(row => row.Id());
        using var response = await client.CreateBatchAsync(ids, bank: bank);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<PayablesWorld> SeedPayablesWorldCoreAsync(ApiFactory factory, string label, int invoices)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var world = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var approver = await TestData.AddUserAsync(ctx, $"{label}-approver-{suffix}@api.test", activeTenantId: tenant.Id);
            var accountant = await TestData.AddUserAsync(ctx, $"{label}-accountant-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, approver.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, accountant.Id, TenantRoles.Accountant);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:accounts_payable");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new PayablesWorld(tenant.Id, foreign.Id, owner.Email!, approver.Email!, accountant.Email!, denied.Email!, reader.Email!, Guid.Empty);
        });
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2020, DateTime.UtcNow.Year + 2);
        await factory.SeedParityRateAsync(world.Tenant);
        var supplier = await factory.AddContactAsync(world.Tenant, "Supplier " + suffix, ContactTypes.Supplier, configure: contact => contact.SetBanking("CH9300762011623852957", null));
        for (var index = 0; index < invoices; index++)
        {
            _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "INV-" + suffix + "-" + index.ToString(CultureInfo.InvariantCulture), Net = 100m + (index * 100m), Posted = true });
        }

        return world with { Supplier = supplier };
    }
}
