// <copyright file="CpqTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

public static class CpqTestSupport
{
    public const string Tiers = "/api/v1/sales/quote-approval-tiers";

    public const string Quotes = "/api/v1/sales/quotes";

    public const string PngBase64 = "iVBORw0KGgoAAQ==";

    public static string PublicPath(string token) => $"/api/v1/public/quote-signatures/{token}";

    public static object TierBody(int level, string name = "Manager", string role = "sales_manager", decimal? maxLine = 10m) => new
    {
        level,
        name,
        approver_role = role,
        max_line_discount_percent = maxLine,
        max_global_discount_percent = 15m,
        min_margin_percent = 20m,
        is_active = true,
    };

    public static object QuoteWithOptionalLines(Guid contact) => new
    {
        contact_id = contact,
        date = "2026-03-01",
        currency = "EUR",
        allow_optional_selection = true,
        items = new object[]
        {
            new { description = "Base", quantity = 1m, unit_price = 100m, tax_rate = 22m, cost_price = 40m, configuration_snapshot = new { labels = new[] { "Red" } } },
            new { description = "Extra A", quantity = 1m, unit_price = 50m, tax_rate = 22m, is_optional = true, is_selected = true },
            new { description = "Extra B", quantity = 1m, unit_price = 30m, tax_rate = 22m, is_optional = true, is_selected = false },
        },
    };

    public static Task<JsonElement> CreateLinkAsync(this HttpClient client, string quoteId, string locale = "en", int? validityHours = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateLinkCoreAsync(client, quoteId, locale, validityHours);
    }

    public static object SignBody(string type = "typed", string? data = null, object? selected = null) => new
    {
        signer_name = "Jane Doe",
        signer_role = "CEO",
        purchase_order_number = "PO-7",
        signature_type = type,
        signature_data = data ?? "Jane Doe",
        selected_optional_item_ids = selected,
        accept_terms = true,
    };

    public static Task<int> ChangeQuoteAsync(this ApiFactory factory, string quoteId, Action<Quote> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        var id = Guid.Parse(quoteId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var quote = await ctx.Quotes.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == id);
            change(quote);
            return await ctx.SaveChangesAsync();
        });
    }

    public static Task<int> AddLinkAsync(this ApiFactory factory, Guid tenant, string quoteId, string token, DateTime expiresAt)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var quote = Guid.Parse(quoteId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var link = new QuoteSignatureRequest(quote, QuoteSignatureToken.Hash(token), "it", expiresAt);
            link.AssignTenant(tenant);
            _ = await ctx.QuoteSignatureRequests.AddAsync(link);
            return await ctx.SaveChangesAsync();
        });
    }

    public static Task<int> AddTierAsync(this ApiFactory factory, Guid tenant, int level)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tier = new QuoteApprovalTier(level, "Seeded", "sales_manager");
            tier.AssignTenant(tenant);
            tier.SetLimits(5m, null, null);
            _ = await ctx.QuoteApprovalTiers.AddAsync(tier);
            return await ctx.SaveChangesAsync();
        });
    }

    public static Task<int> ApproveAsync(this ApiFactory factory, Guid tenant, string quoteId, int level)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var quote = Guid.Parse(quoteId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var request = new QuoteApprovalRequest(quote, level, "sales_manager");
            request.AssignTenant(tenant);
            request.Approve(approvedBy: null, DateTime.UtcNow);
            _ = await ctx.QuoteApprovalRequests.AddAsync(request);
            return await ctx.SaveChangesAsync();
        });
    }

    public static Task<string> CreateDiscountedQuoteAsync(this HttpClient client, Guid contact)
    {
        ArgumentNullException.ThrowIfNull(client);
        var body = new
        {
            contact_id = contact,
            date = "2026-03-01",
            currency = "EUR",
            items = new[] { new { description = "Discounted", quantity = 1m, unit_price = 100m, tax_rate = 22m, discount_percentage = 30m } },
        };
        return CreateQuoteIdAsync(client, body);
    }

    private static async Task<JsonElement> CreateLinkCoreAsync(HttpClient client, string quoteId, string locale, int? validityHours)
    {
        using var response = await client.PostAsJsonAsync($"{Quotes}/{quoteId}/signature-links", new { locale, validity_hours = validityHours });
        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return body.GetProperty("data").Clone();
    }

    private static async Task<string> CreateQuoteIdAsync(HttpClient client, object body) => (await client.CreateAsync(Quotes, body)).Id();

    /// <summary>
    /// A host whose anonymous quote signature routes are not throttled and whose front end has an address.
    /// </summary>
    public class OpenFactory : ApiFactory
    {
        /// <inheritdoc/>
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["RateLimiting:QuoteSignaturePermitsPerMinute"] = "10000";
            settings["App:FrontendUrl"] = "https://app.example.test/";
        }
    }

    /// <summary>
    /// A host that allows two requests per minute to the anonymous quote signature routes.
    /// </summary>
    public sealed class ThrottledFactory : ApiFactory
    {
        /// <inheritdoc/>
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["RateLimiting:QuoteSignaturePermitsPerMinute"] = "2";
        }
    }
}
