// <copyright file="SalesBoundedContextTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Routes, valid bodies and helpers of the sales bounded context HTTP tests.
/// </summary>
public static class SalesBoundedContextTestSupport
{
    /// <summary>
    /// The route prefix of the module.
    /// </summary>
    public const string Root = "/api/v1/sales-bounded-context";

    /// <summary>
    /// Gets the resources of the module with a valid creation body each.
    /// </summary>
    public static IReadOnlyDictionary<string, object> Resources { get; } = new Dictionary<string, object>(StringComparer.Ordinal)
    {
        ["dossiers"] = new { company_name = "Acme AG", country = "CH", uid_number = "CHE-123.456.789", credit_limit = 10000, current_exposure = 2000, overdue_balance = 100 },
        ["leads"] = new { full_name = "Lead One", email = "lead@example.test", source_channel = "web" },
        ["opportunities"] = new { title = "Big deal", weighted_value = 1000, win_probability_pct = 40 },
        ["cpq-configurations"] = new { product_family = "Pumps" },
        ["quotes"] = new { title = "Quote one", lines = new object[] { new { description = "Item", quantity = 2, unit_price = 100, discount_pct = 10, tax_rate = 8.1 } } },
        ["orders"] = new { order_kind = "sales_order" },
        ["pricing-guardrails"] = new { name = "Guardrail", base_unit_price = 100, unit_cost = 60, discount_pct = 10 },
        ["subscriptions"] = new { plan_name = "Pro", base_recurring_amount = 120, billing_cycle = "monthly" },
        ["ddt-invoices"] = new { document_kind = "ddt_it", total_net = 100 },
        ["commissions"] = new { agent_name = "Rita", agent_jurisdiction = "IT", accrual_basis = "invoiced", commissionable_base = 100000 },
        ["portal-transactions"] = new { transaction_type = "online_payment" },
        ["marketing-campaigns"] = new { name = "Spring campaign" },
        ["tenders"] = new { title = "City tender", procurement_framework = "private_rfp", contracting_authority = "City", bid_amount = 5000 },
        ["gdo-rebates"] = new { gdo_chain_name = "Coop", sell_in_volume_amount = 100000 },
        ["reverse-returns"] = new { return_reason = "Damaged", b_stock_grade = "grade_a_like_new", return_net_amount = 10 },
        ["van-routes"] = new { driver_agent_name = "Luca", vehicle_plate = "TI 1234", loaded_stock_qty = 10, sold_stock_qty = 6, returned_unsold_qty = 4, expected_cash_amount = 100, collected_cash_amount = 90 },
        ["franchising-affiliates"] = new { store_name = "Store", sell_out_turnover = 100000 },
        ["surveys"] = new { nps_score = 9, csat_score = 5 },
        ["welfare-conventions"] = new { partner_company_name = "Acme", corporate_email_domain = "acme.test", employee_email = "emp@acme.test", cral_badge_number = "B1", welfare_regime = "it_art51_tuir", gross_basket_amount = 100 },
    };

    /// <summary>
    /// Gets a body that fails the validation of the resource: an empty body, or a mistyped field when nothing is required.
    /// </summary>
    /// <param name="resource">The resource.</param>
    /// <returns>The invalid body.</returns>
    public static object InvalidBody(string resource) =>
        string.Equals(resource, "subscriptions", StringComparison.Ordinal) ? new { base_recurring_amount = "abc" } : new { };

    /// <summary>
    /// Creates a record of a resource and returns its identifier.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="resource">The resource.</param>
    /// <param name="body">The body, or the valid one of the resource.</param>
    /// <returns>The identifier.</returns>
    public static Task<string> CreateRecordAsync(this HttpClient client, string resource, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateRecordCoreAsync(client, resource, body);
    }

    /// <summary>
    /// Sends a POST and returns the response with its status asserted.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The "data" element.</returns>
    public static Task<JsonElement> SendPostAsync(this HttpClient client, string path, object body, HttpStatusCode expected)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendPostCoreAsync(client, path, body, expected);
    }

    /// <summary>
    /// Adds a member of the tenant that has the module explicitly denied.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The e-mail of the user.</returns>
    public static async Task<string> AddDeniedMemberAsync(this ApiFactory factory, Guid tenant) =>
        (await factory.AddMemberAsync(tenant, "sbc-denied", TenantRoles.Member, "deny:sales_bounded_context")).Email;

    /// <summary>
    /// Adds a plain member of the tenant (writes the module but is not a manager).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The e-mail of the user.</returns>
    public static async Task<string> AddPlainMemberAsync(this ApiFactory factory, Guid tenant) =>
        (await factory.AddMemberAsync(tenant, "sbc-member", TenantRoles.Member)).Email;

    private static async Task<string> CreateRecordCoreAsync(HttpClient client, string resource, object? body)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/{resource}", body ?? Resources[resource]);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }

    private static async Task<JsonElement> SendPostCoreAsync(HttpClient client, string path, object body, HttpStatusCode expected)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(expected, response.StatusCode);
        var json = await response.ReadJsonAsync();
        return json.TryGetProperty("data", out var data) ? data.Clone() : json.Clone();
    }
}
