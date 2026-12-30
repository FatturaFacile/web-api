// <copyright file="AssistantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Assistant;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests for all 7 Assistant endpoints, all 8 catalogue queries,
/// read-only execution, tenant isolation, RBAC, threads, feedback, and question logs.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class AssistantTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/assistant";

    /// <summary>
    /// Unauthenticated requests to any Assistant endpoint return 401 Unauthorized.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AnonymousRequests_ReturnUnauthorized()
    {
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostJsonAsync($"{Root}/ask", new { question = "crediti aperti" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAtAsync($"{Root}/catalogue")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAtAsync($"{Root}/logs")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostJsonAsync($"{Root}/logs/{Guid.NewGuid()}/feedback", new { rating = "helpful" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAtAsync($"{Root}/threads")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAtAsync($"{Root}/threads/{Guid.NewGuid()}")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.DeleteAtAsync($"{Root}/threads/{Guid.NewGuid()}")).StatusCode);
    }

    /// <summary>
    /// A question is answered from the catalogue using only the active tenant's data.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ask_AnswersFromCatalogueWithTenantDataOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantTenantData");
        await SeedInvoiceAsync(world.Tenant, 1000m, 0m, new DateOnly(2026, 3, 10));
        await SeedInvoiceAsync(world.Tenant, 500m, 200m, new DateOnly(2026, 3, 11));
        await SeedInvoiceAsync(world.Foreign, 99999m, 0m, new DateOnly(2026, 3, 12));

        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "acct", TenantRoles.Accountant);
        using var client = await factory.CreateBearerClientAsync(accountantEmail);

        using var response = await client.PostJsonAsync($"{Root}/ask", new { question = "Quanto ci devono i clienti?" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("answered", data.GetProperty("outcome").GetString());
        Assert.Equal("open_receivables", data.GetProperty("query").GetString());
        var rows = data.GetProperty("rows");
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(1300m, rows[0].GetProperty("open_amount").GetDecimal());
    }

    /// <summary>
    /// Every one of the 8 catalogue queries executes read-only and stays strictly inside the active tenant.
    /// </summary>
    /// <param name="question">The natural-language question.</param>
    /// <param name="expectedKey">The expected catalogue query key.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("crediti aperti", "open_receivables")]
    [InlineData("fatture scadute", "overdue_receivables")]
    [InlineData("top clienti 2026", "top_customers")]
    [InlineData("fatturato 2026", "revenue_by_month")]
    [InlineData("da pagare", "open_payables")]
    [InlineData("fatture da approvare", "invoices_awaiting_approval")]
    [InlineData("liquidità", "cash_position")]
    [InlineData("contratti in scadenza nei prossimi 30 giorni", "expiring_contracts")]
    public async Task Ask_AllEightCatalogueQueriesStayInsideTenant(string question, string expectedKey)
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantAllQueries_" + expectedKey);
        await SeedInvoiceAsync(world.Foreign, 99999m, 0m, new DateOnly(2026, 3, 10), dueDate: new DateOnly(2020, 1, 1));
        await SeedBankAccountAsync(world.Foreign, 77777m);
        await SeedPassiveInvoiceAsync(world.Foreign, 5000m);
        await SeedSupplierContractAsync(world.Foreign, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10));

        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var response = await owner.PostJsonAsync($"{Root}/ask", new { question });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("answered", data.GetProperty("outcome").GetString());
        Assert.Equal(expectedKey, data.GetProperty("query").GetString());
        Assert.Equal(0, data.GetProperty("rows").GetArrayLength());
    }

    /// <summary>
    /// The read-only runner forces the database to refuse writes.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadOnlyRunner_RefusesDatabaseWrites()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantReadOnlyRunner");
        await using var scope = factory.Services.CreateAsyncScope();
        var runner = scope.ServiceProvider.GetRequiredService<IAssistantReadOnlyRunner>();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Persistence.ApplicationDbContext>();

        _ = await Assert.ThrowsAnyAsync<Exception>(() =>
            runner.RunAsync(
                async ct => await db.Database.ExecuteSqlRawAsync(
                    "UPDATE tenants SET name = 'Hacked' WHERE id = {0}",
                    [world.Tenant],
                    ct),
                CancellationToken.None));

        var tenantName = await factory.InGlobalScopeAsync(async ctx =>
            await ctx.Tenants.Where(t => t.Id == world.Tenant).Select(t => t.Name).SingleAsync());
        Assert.NotEqual("Hacked", tenantName);
    }

    /// <summary>
    /// A question outside the caller's role is logged as forbidden, and the catalogue hides it.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AskAndCatalogue_RespectModulePermissions()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantRbac");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "member", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var askResp = await member.PostJsonAsync($"{Root}/ask", new { question = "Qual è la liquidità?" });
        Assert.Equal(HttpStatusCode.OK, askResp.StatusCode);
        var askData = (await askResp.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("forbidden", askData.GetProperty("outcome").GetString());
        Assert.Equal(0, askData.GetProperty("rows").GetArrayLength());

        using var catResp = await member.GetAtAsync($"{Root}/catalogue");
        Assert.Equal(HttpStatusCode.OK, catResp.StatusCode);
        var keys = (await catResp.ReadJsonAsync())
            .GetProperty("data")
            .EnumerateArray()
            .Select(e => e.GetProperty("key").GetString())
            .ToList();

        Assert.Contains("open_receivables", keys);
        Assert.DoesNotContain("cash_position", keys);
        Assert.DoesNotContain("expiring_contracts", keys);

        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "denied", TenantRoles.Member, "deny:assistant");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        Assert.Equal(HttpStatusCode.Forbidden, (await denied.GetAtAsync($"{Root}/catalogue")).StatusCode);
    }

    /// <summary>
    /// Only owners and administrators can read the logs, scoped to their tenant, with outcome, user_id, and date filters.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Logs_RequireOwnerOrAdminAndSupportFiltering()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantLogs");
        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "acct", TenantRoles.Accountant);
        var (adminId, adminEmail) = await factory.AddMemberAsync(world.Tenant, "admin", TenantRoles.Admin);
        var (_, foreignAdminEmail) = await factory.AddMemberAsync(world.Foreign, "fadmin", TenantRoles.Admin);

        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);
        _ = await accountant.PostJsonAsync($"{Root}/ask", new { question = "Che tempo fa domani?" });
        _ = await accountant.PostJsonAsync($"{Root}/ask", new { question = "crediti aperti" });
        Assert.Equal(HttpStatusCode.Forbidden, (await accountant.GetAtAsync($"{Root}/logs")).StatusCode);

        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        _ = await admin.PostJsonAsync($"{Root}/ask", new { question = "Che ore sono?" });

        using var allLogs = await admin.GetAtAsync($"{Root}/logs");
        Assert.Equal(HttpStatusCode.OK, allLogs.StatusCode);
        Assert.Equal(3, (await allLogs.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());

        using var unmatched = await admin.GetAtAsync($"{Root}/logs?outcome=unmatched");
        Assert.Equal(2, (await unmatched.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());

        using var byUser = await admin.GetAtAsync($"{Root}/logs?user_id={adminId}");
        Assert.Equal(1, (await byUser.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());

        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        using var byDate = await admin.GetAtAsync($"{Root}/logs?from={today}&to={today}");
        Assert.Equal(3, (await byDate.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());

        using var futureDate = await admin.GetAtAsync($"{Root}/logs?from=2999-01-01");
        Assert.Equal(0, (await futureDate.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.GetAtAsync($"{Root}/logs?outcome=nope")).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.GetAtAsync($"{Root}/logs?from=2027-02-01&to=2027-01-01")).StatusCode);

        using var foreignAdmin = await factory.CreateBearerClientAsync(foreignAdminEmail);
        using var foreignLogs = await foreignAdmin.GetAtAsync($"{Root}/logs");
        Assert.Equal(0, (await foreignLogs.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    /// <summary>
    /// Questions are grouped into caller-owned threads that can be continued, listed, inspected, and deleted,
    /// while another user's or another tenant's thread cannot be used or read.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Threads_LifecycleAndOwnershipIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantThreads");
        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "acct", TenantRoles.Accountant);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);

        using var firstResp = await accountant.PostJsonAsync($"{Root}/ask", new { question = "crediti aperti" });
        var firstThreadId = (await firstResp.ReadJsonAsync()).GetProperty("data").GetProperty("thread_id").GetString() ?? string.Empty;

        using var secondResp = await accountant.PostJsonAsync($"{Root}/ask", new { question = "Che tempo fa domani?", thread_id = firstThreadId });
        Assert.Equal(firstThreadId, (await secondResp.ReadJsonAsync()).GetProperty("data").GetProperty("thread_id").GetString());

        using var otherResp = await accountant.PostJsonAsync($"{Root}/ask", new { question = "liquidità" });
        var otherThreadId = (await otherResp.ReadJsonAsync()).GetProperty("data").GetProperty("thread_id").GetString() ?? string.Empty;
        Assert.NotEqual(firstThreadId, otherThreadId);

        using var listResp = await accountant.GetAtAsync($"{Root}/threads");
        var listData = (await listResp.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, listData.GetArrayLength());
        Assert.Equal("liquidità", listData[0].GetProperty("title").GetString());
        Assert.False(listData[0].TryGetProperty("messages", out _));

        using var showResp = await accountant.GetAtAsync($"{Root}/threads/{firstThreadId}");
        var messages = (await showResp.ReadJsonAsync()).GetProperty("data").GetProperty("messages");
        Assert.Equal(2, messages.GetArrayLength());
        Assert.Equal("crediti aperti", messages[0].GetProperty("question").GetString());
        Assert.Equal("Che tempo fa domani?", messages[1].GetProperty("question").GetString());

        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await owner.PostJsonAsync($"{Root}/ask", new { question = "crediti aperti", thread_id = firstThreadId })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.GetAtAsync($"{Root}/threads/{firstThreadId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.DeleteAtAsync($"{Root}/threads/{firstThreadId}")).StatusCode);
        Assert.Equal(0, (await (await owner.GetAtAsync($"{Root}/threads")).ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var deleteResp = await accountant.DeleteAtAsync($"{Root}/threads/{firstThreadId}");
        Assert.Equal(HttpStatusCode.OK, deleteResp.StatusCode);
        Assert.Equal(1, (await (await accountant.GetAtAsync($"{Root}/threads")).ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, (await accountant.GetAtAsync($"{Root}/threads/{firstThreadId}")).StatusCode);
    }

    /// <summary>
    /// A user can rate their own answer and admins see the rating in the logs; other users get 404.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Feedback_RatesOwnAnswerAndVisibleInLogs()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssistantFeedback");
        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "acct", TenantRoles.Accountant);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);

        using var askResp = await accountant.PostJsonAsync($"{Root}/ask", new { question = "Che tempo fa domani?" });
        var logId = (await askResp.ReadJsonAsync()).GetProperty("data").GetProperty("log_id").GetString() ?? string.Empty;

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await accountant.PostJsonAsync($"{Root}/logs/{logId}/feedback", new { rating = "amazing" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await accountant.PostJsonAsync($"{Root}/ask", new { question = string.Empty })).StatusCode);

        using var badResp = await accountant.PostJsonAsync($"{Root}/logs/{logId}/feedback", new { rating = "not_helpful", comment = "It did not understand" });
        Assert.Equal(HttpStatusCode.OK, badResp.StatusCode);
        Assert.Equal("not_helpful", (await badResp.ReadJsonAsync()).GetProperty("data").GetProperty("feedback").GetString());

        using var goodResp = await accountant.PostJsonAsync($"{Root}/logs/{logId}/feedback", new { rating = "helpful" });
        Assert.Equal(HttpStatusCode.OK, goodResp.StatusCode);
        var goodData = (await goodResp.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("helpful", goodData.GetProperty("feedback").GetString());
        Assert.Equal(JsonValueKind.Null, goodData.GetProperty("feedback_comment").ValueKind);

        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.PostJsonAsync($"{Root}/logs/{logId}/feedback", new { rating = "helpful" })).StatusCode);

        using var logsResp = await owner.GetAtAsync($"{Root}/logs");
        Assert.Equal("helpful", (await logsResp.ReadJsonAsync()).GetProperty("data")[0].GetProperty("feedback").GetString());
    }

    private Task SeedInvoiceAsync(Guid tenantId, decimal gross, decimal paid, DateOnly date, DateOnly? dueDate = null) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(null, "Customer " + Guid.NewGuid().ToString("N")[..6], null, null);
            contact.AssignTenant(tenantId);
            _ = ctx.Contacts.Add(contact);

            var invoice = new Invoice(contact.Id, "INV-" + Guid.NewGuid().ToString("N")[..6], InvoiceTypes.Standard, date, "CHF");
            invoice.AssignTenant(tenantId);
            invoice.SetDueDate(dueDate ?? date);
            invoice.SetTotals(gross, 0m, gross, 0m, gross);
            if (paid > 0m)
            {
                invoice.ApplyCollected(paid);
            }

            _ = ctx.Invoices.Add(invoice);
            return await ctx.SaveChangesAsync();
        });

    private Task SeedBankAccountAsync(Guid tenantId, decimal balance) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new BankAccount("Test Bank", "CH9300762011623852957");
            account.AssignTenant(tenantId);
            account.OpenWith(balance);
            _ = ctx.Set<BankAccount>().Add(account);
            return await ctx.SaveChangesAsync();
        });

    private Task SeedPassiveInvoiceAsync(Guid tenantId, decimal totalAmount) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var supplier = new Contact(ContactTypes.Supplier, "CH");
            supplier.SetLegalProfile(null, "Supplier " + Guid.NewGuid().ToString("N")[..6], null, null);
            supplier.AssignTenant(tenantId);
            _ = ctx.Contacts.Add(supplier);

            var passive = new PassiveInvoice(supplier.Id, "PINV-" + Guid.NewGuid().ToString("N")[..6], new DateOnly(2026, 3, 1));
            passive.AssignTenant(tenantId);
            passive.SetAmounts(totalAmount, totalAmount, 0m, 0m, 0m, 0m);
            _ = ctx.PassiveInvoices.Add(passive);
            return await ctx.SaveChangesAsync();
        });

    private Task SeedSupplierContractAsync(Guid tenantId, DateOnly endsAt) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var supplier = new Contact(ContactTypes.Supplier, "CH");
            supplier.SetLegalProfile(null, "Contract Supplier " + Guid.NewGuid().ToString("N")[..6], null, null);
            supplier.AssignTenant(tenantId);
            _ = ctx.Contacts.Add(supplier);

            // The contract points at the supplier record, which shares the identifier of its contact
            var record = new Supplier(supplier.Id, "SUP-" + Guid.NewGuid().ToString("N")[..6], "Contract Supplier");
            record.AssignTenant(tenantId);
            _ = ctx.Set<Supplier>().Add(record);

            var contract = new SupplierContract(
                supplier.Id,
                "SC-" + Guid.NewGuid().ToString("N")[..6],
                "Service Agreement",
                SupplierContractTypes.Framework,
                endsAt.AddDays(-365),
                endsAt);
            contract.AssignTenant(tenantId);
            contract.ChangeStatus(SupplierContractStatuses.Active);
            _ = ctx.Set<SupplierContract>().Add(contract);
            return await ctx.SaveChangesAsync();
        });
}
