// <copyright file="DunningTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds overdue invoices and drives the dunning proposal and generation of the HTTP tests.
/// </summary>
public static class DunningTestSupport
{
    /// <summary>The root of the dunning routes.</summary>
    public const string Root = "/api/v1/debt-collection";

    /// <summary>The day the proposals are computed on.</summary>
    public const string AsOf = "2025-02-05";

    /// <summary>Adds an open invoice that fell due on 2025-01-01.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="amount">The open amount.</param>
    /// <returns>The identifier of the open item.</returns>
    public static Task<Guid> AddOverdueItemAsync(this ApiFactory factory, Guid tenant, Guid customer, decimal amount = 500m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new ReceivableOpenItem(customer, null, 1);
            item.AssignTenant(tenant);
            item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-DC-" + Guid.NewGuid().ToString("N")[..6], "EUR", amount, new DateOnly(2024, 12, 1), new DateOnly(2025, 1, 1));
            _ = ctx.ReceivableItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
    }

    /// <summary>Builds the generation body of the first proposed group of a proposal.</summary>
    /// <param name="proposal">The data of the proposal response.</param>
    /// <param name="extra">Extra fields of the body.</param>
    /// <returns>The body.</returns>
    public static IReadOnlyDictionary<string, object?> GenerationBody(JsonElement proposal, params (string Key, object? Value)[] extra)
    {
        var group = proposal.GetProperty("groups").EnumerateArray().First();
        var body = new Dictionary<string, object?>
        {
            ["as_of"] = AsOf,
            ["groups"] = new[]
            {
                new
                {
                    customer_id = group.GetProperty("customer_id").GetGuid(),
                    currency = group.GetProperty("currency").GetString(),
                    level = group.GetProperty("level").GetInt32(),
                    receivable_item_ids = group.GetProperty("receivable_item_ids").EnumerateArray().Select(i => i.GetGuid()).ToArray(),
                },
            },
        };
        foreach (var (key, value) in extra)
        {
            body[key] = value;
        }

        return body;
    }
}
