// <copyright file="CreditManagementTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.BlanketAgreementsTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the credit management integration tests: the two controllers of the credit endpoints, the users with and without
/// the credit manager role and the seeding of limits and holds.
/// </summary>
public static class CreditManagementTestSupport
{
    public const string CustomerCreditRoot = "/api/v1/invoicing/customer-credit";

    public const string ReceivablesRoot = "/api/v1/invoicing/receivables";

    public const string SalesRole = "sales";

    public const string SalesManagerRole = "sales_manager";

    /// <summary>
    /// Adds a user with a role that can write the invoicing module and, depending on the role, manage credit.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="label">The label of the email address.</param>
    /// <param name="role">The role key.</param>
    /// <returns>The email address of the user.</returns>
    public static Task<string> AddUserWithRoleAsync(this ApiFactory factory, Guid tenantId, string label, string role)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"{label}-{role}-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, role);
            return user.Email!;
        });
    }

    public static Task<Guid> SeedLimitAsync(this ApiFactory factory, Guid tenantId, Guid customerId, decimal granted = 1000m, int fromOffset = -30, int? toOffset = null, CreditReactionPolicy reaction = CreditReactionPolicy.Warning)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var from = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(fromOffset);
            var limit = new CreditLimit(customerId, "EUR", granted, from);
            limit.Apply(new CreditLimitTerms("EUR", granted, 0m, InsurerName: null, PolicyNumber: null, 0m, MaxOverdueDays: null, 0m, reaction, from, toOffset is { } to ? DateOnly.FromDateTime(DateTime.UtcNow).AddDays(to) : null, IsActive: true, Notes: null));
            limit.AssignTenant(tenantId);
            _ = ctx.CreditLimits.Add(limit);
            _ = await ctx.SaveChangesAsync();
            return limit.Id;
        });
    }

    public static async Task<Guid> SeedHoldAsync(this ApiFactory factory, HttpClient owner, Guid tenantId, Guid customerId)
    {
        var order = await owner.CreateOrderAsync(customerId);
        var orderId = Guid.Parse(order.Id());
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var hold = new SalesOrderHold(orderId, CreditStatuses.HoldTypeCreditLimit, "Over the credit limit", DateTime.UtcNow);
            hold.AssignTenant(tenantId);
            _ = ctx.SalesOrderHolds.Add(hold);
            _ = await ctx.SaveChangesAsync();
            return hold.Id;
        });
    }

    public static object LimitBody(Guid customer, decimal granted = 1000m, int fromOffset = -10, int? toOffset = null, string reaction = "warning", decimal? insured = null, string? policy = null) => new
    {
        customer_id = customer,
        currency = "EUR",
        granted_limit = granted,
        insured_limit = insured,
        policy_number = policy,
        reaction_policy = reaction,
        valid_from = DateText(fromOffset),
        valid_to = toOffset is { } to ? DateText(to) : null,
    };

    public static async Task<JsonElement> CreateLimitAsync(this HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync($"{ReceivablesRoot}/credit-limits", body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    public static async Task<JsonElement> GrantOverrideAsync(this HttpClient client, Guid customer, string scope = "order", string reason = "Strategic customer")
    {
        using var response = await client.PostAsJsonAsync($"{ReceivablesRoot}/customers/{customer}/overrides", new { scope, reason });
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    /// <summary>Adds a member with a role to the tenant and returns the identifier of the user.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="label">The label of the email address.</param>
    /// <param name="role">The role key.</param>
    /// <returns>The user.</returns>
    public static Task<Guid> AddCollectorAsync(this ApiFactory factory, Guid tenantId, string label, string role)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"{label}-{role}-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, role);
            return user.Id;
        });
    }

    /// <summary>Records the payment of an invoice in full.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="amount">The amount collected.</param>
    /// <returns>A task that completes when the payment is stored.</returns>
    public static Task PayInvoiceAsync(this ApiFactory factory, Guid invoiceId, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = await ctx.Invoices.IgnoreQueryFilters().FirstAsync(i => i.Id == invoiceId);
            invoice.ApplyCollected(amount);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    public static async Task<JsonElement> GetCreditDataAsync(this HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
