// <copyright file="ReceivablesAnalyticsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the receivables analytics tests (dashboard, aging, DSO, provision, sales reports): the routes, a seeded world
/// of invoices and the direct seeding of the credit limits and overrides no endpoint of this slice creates.
/// </summary>
public static class ReceivablesAnalyticsTestSupport
{
    public const string Root = "/api/v1/invoicing/receivables";

    public const string ReportsRoot = "/api/v1/invoicing/reports";

    public const string SalesRole = "sales";

    public const string SalesManagerRole = "sales_manager";

    /// <summary>
    /// Writes a day relative to today as the API reads it.
    /// </summary>
    /// <param name="offsetDays">The days from today (negative: in the past).</param>
    /// <returns>The day as "yyyy-MM-dd".</returns>
    public static string Days(int offsetDays) =>
        DateOnly.FromDateTime(DateTime.UtcNow).AddDays(offsetDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Creates a (posted) invoice of 100 net and 122 gross for a customer.
    /// </summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="dateOffset">The days from today of the invoice date.</param>
    /// <param name="dueOffset">The days from today of the due date.</param>
    /// <returns>The invoice.</returns>
    public static Task<JsonElement> CreateDatedInvoiceAsync(this HttpClient client, Guid customer, int dateOffset, int dueOffset)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateInvoiceAsync(customer, "standard", Days(dateOffset), Days(dueOffset));
    }

    /// <summary>
    /// Adds a user of the tenant with a role.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="role">The role of the user.</param>
    /// <returns>The email of the user.</returns>
    public static Task<string> AddUserWithRoleAsync(this ApiFactory factory, Guid tenantId, string role)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var email = $"{role}-{Guid.NewGuid():N}@api.test";
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, role);
            return email;
        });
    }

    /// <summary>
    /// Grants a credit limit that blocks the orders over it.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="granted">The granted limit.</param>
    /// <returns>A task that completes when the limit is stored.</returns>
    public static Task AddCreditLimitAsync(this ApiFactory factory, Guid tenantId, Guid customer, decimal granted)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var validFrom = new DateOnly(2020, 1, 1);
            var limit = new CreditLimit(customer, "EUR", granted, validFrom);
            limit.AssignTenant(tenantId);
            limit.Apply(new CreditLimitTerms("EUR", granted, 0m, null, null, 0m, null, 0m, CreditReactionPolicy.BlockOrder, validFrom, null, true, null));
            ctx.CreditLimits.Add(limit);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>
    /// Grants a credit override to a customer.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="customer">The customer.</param>
    /// <returns>A task that completes when the override is stored.</returns>
    public static Task AddCreditOverrideAsync(this ApiFactory factory, Guid tenantId, Guid customer)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var grant = new CustomerCreditOverride(customer, CreditScope.Order.ToWire(), "Key account", Guid.NewGuid());
            grant.AssignTenant(tenantId);
            ctx.CustomerCreditOverrides.Add(grant);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }
}
