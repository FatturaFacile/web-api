// <copyright file="CommissionsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the sales commissions integration tests.
/// </summary>
public static class CommissionsTestSupport
{
    public const string Root = "/api/v1/invoicing";

    public const string StatementsRoot = Root + "/commission-statements";

    public const string AccrueRoute = Root + "/commissions/accrue";

    public const string TargetsRoot = Root + "/sales-targets";

    public const string TeamsRoot = Root + "/sales-teams";

    public const string SettingsRoot = Root + "/commission-settings";

    public static readonly DateOnly March = new(2026, 3, 10);

    public static object Period(string from = "2026-03-01", string to = "2026-03-31") => new { from, to };

    public static object StatementBody(Guid representative, string from = "2026-03-01", string to = "2026-03-31") =>
        new { sales_representative_id = representative, from, to };

    public static Task<Guid> AddRepresentativeAsync(this ApiFactory factory, Guid tenantId, decimal rate = 10m, string name = "Rita", Guid? user = null, Guid? team = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var representative = new SalesRepresentative("R-" + Guid.NewGuid().ToString("N")[..8], name, rate);
            representative.AssignTenant(tenantId);
            representative.LinkUser(user);
            representative.AssignToTeam(team);
            _ = ctx.SalesRepresentatives.Add(representative);
            _ = await ctx.SaveChangesAsync();
            return representative.Id;
        });
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A seeding helper whose optional arguments are always passed by name.")]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder mirrors the fields of the invoice.")]
    public static Task<Guid> SeedIssuedInvoiceAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid contactId,
        DateOnly date,
        decimal net,
        Guid? agent = null,
        string type = InvoiceTypes.Standard,
        string currency = "EUR",
        Guid? order = null,
        Guid? original = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(contactId, "INV-" + Guid.NewGuid().ToString("N")[..8], type, date, currency);
            invoice.AssignTenant(tenantId);
            invoice.SetTotals(net, 0m, net, 0m, net);
            invoice.SetSources(null, order, null, null, original);
            invoice.Approve();
            invoice.Issue(DateTime.UtcNow, null);
            _ = ctx.Invoices.Add(invoice);
            ctx.Entry(invoice).Property(nameof(Invoice.SalesRepId)).CurrentValue = agent;
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    public static Task<Guid> SeedOrderAsync(this ApiFactory factory, Guid tenantId, Guid contactId, Guid? agent)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(contactId, "SO-" + Guid.NewGuid().ToString("N")[..8], new DateOnly(2026, 3, 1), "EUR");
            order.AssignTenant(tenantId);
            _ = ctx.SalesOrders.Add(order);
            ctx.Entry(order).Property(nameof(SalesOrder.SalesRepId)).CurrentValue = agent;
            _ = await ctx.SaveChangesAsync();
            return order.Id;
        });
    }

    public static Task<(Guid UserId, string Email)> AddMemberAsync(this ApiFactory factory, Guid tenantId, string label, string role, params string[] permissions)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"{label}-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, role, permissions);
            return (user.Id, user.Email!);
        });
    }

    public static Task<(Guid UserId, string Email)> AddAgentUserAsync(this ApiFactory factory, Guid tenantId, string label) =>
        factory.AddMemberAsync(tenantId, label, TenantRoles.Member, "invoicing.read", "invoicing.write");

    public static Task<JsonElement> PostDataAsync(this HttpClient client, string path, object body, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendDataAsync(client, HttpMethod.Post, path, body, expected);
    }

    public static Task<JsonElement> PutDataAsync(this HttpClient client, string path, object body, HttpStatusCode expected = HttpStatusCode.OK) =>
        SendDataAsync(client, HttpMethod.Put, path, body, expected);

    public static Task<JsonElement> StatementOfAsync(this HttpClient client, Guid representative)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateStatementAsync(client, representative);
    }

    public static string TextOf(this JsonElement element, string property) => element.GetProperty(property).GetString()!;

    private static async Task<JsonElement> SendDataAsync(HttpClient client, HttpMethod method, string path, object body, HttpStatusCode expected)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body) };
        using var response = await client.SendAsync(request);
        var json = await response.ReadJsonAsync();
        Assert.Equal(expected, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateStatementAsync(HttpClient client, Guid representative)
    {
        _ = await client.PostDataAsync(AccrueRoute, Period());
        return await client.PostDataAsync(StatementsRoot, StatementBody(representative), HttpStatusCode.Created);
    }
}
