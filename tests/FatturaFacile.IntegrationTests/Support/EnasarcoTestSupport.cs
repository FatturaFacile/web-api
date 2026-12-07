// <copyright file="EnasarcoTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the ENASARCO HTTP tests: the route, the posting accounts of the VAT world, agents with their invoices and a PUT with an
/// idempotency key.
/// </summary>
public static class EnasarcoTestSupport
{
    /// <summary>
    /// The route of the ENASARCO endpoints.
    /// </summary>
    public const string EnasarcoRoot = Root + "/enasarco";

    /// <summary>
    /// The route of the parameters.
    /// </summary>
    public const string EnasarcoParametersRoot = EnasarcoRoot + "/parameters";

    /// <summary>
    /// The route of the principal statements.
    /// </summary>
    public const string EnasarcoStatementsRoot = EnasarcoRoot + "/principal-statements";

    /// <summary>
    /// The route of the summary.
    /// </summary>
    public const string EnasarcoSummaryRoot = EnasarcoRoot + "/summary";

    /// <summary>
    /// Builds the body of valid parameters for a year and an agent type.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="agentType">The agent type.</param>
    /// <returns>The body.</returns>
    public static object ParameterBody(int year = 2026, string agentType = "single_mandate") => new
    {
        year,
        agent_type = agentType,
        rate_percent = 10,
        agent_share_percent = 50,
        annual_ceiling = 1000,
        source = "Test circular",
    };

    /// <summary>
    /// Points the purchase expense and payables roles of the ledger at the expense account and a liability account of the world.
    /// </summary>
    /// <param name="world">The world.</param>
    /// <returns>A task that completes when the settings are saved.</returns>
    public static Task ConfigurePostingAccountsAsync(this VatWorld world)
    {
        ArgumentNullException.ThrowIfNull(world);
        return ConfigureCoreAsync(world);
    }

    /// <summary>
    /// Adds a supplier contact (the agent) to a tenant.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier of the contact.</returns>
    public static Task<Guid> AddAgentAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.AddContactAsync(tenantId, name, ContactTypes.Supplier);
    }

    /// <summary>
    /// Adds a supplier invoice of an agent that carries an ENASARCO withholding (type "RT04").
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="agent">The agent (the supplier).</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="number">The invoice number.</param>
    /// <returns>A task that completes when the invoice is saved.</returns>
    public static Task AddAgentInvoiceAsync(this ApiFactory factory, Guid tenantId, Guid agent, DateOnly date, decimal net, string number)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(agent, number, date);
            invoice.AssignTenant(tenantId);
            invoice.SetKind("TD01", "EUR");
            invoice.SetAmounts(net, net, 0m, 0m, 0m, 0m);
            ctx.PassiveInvoices.Add(invoice);
            var withholding = new PassiveInvoiceWithholding(invoice.Id, agent, "RT04", 10m, net / 10m);
            withholding.AssignTenant(tenantId);
            ctx.PassiveInvoiceWithholdings.Add(withholding);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Sends a PUT with an idempotency key.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="key">The idempotency key.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PutIdempotentJsonAsync(this HttpClient client, string path, object body, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        var request = new HttpRequestMessage(HttpMethod.Put, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private static async Task ConfigureCoreAsync(VatWorld world)
    {
        using var response = await world.Client.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { purchase_expense = world.Expense, payables = world.Settlement } });
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}
