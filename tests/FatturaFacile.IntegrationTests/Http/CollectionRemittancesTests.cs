// <copyright file="CollectionRemittancesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The dictionary, the credit lines with their dashboard and the receivables a remittance can take.</summary>
/// <param name="factory">The API host.</param>
public sealed class CollectionRemittancesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collection-remittances";
    private const string Lines = Root + "/credit-lines";
    private const string ItIban = "IT60X0542811101000000123456";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Dictionary_ListsTheTypesOfTheCountry()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrDictionary");
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "/dictionary");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("IT", data.GetProperty("country").GetString());
        Assert.Contains(data.GetProperty("batch_types").EnumerateArray(), t => string.Equals(t.GetString(), "CBI_RIBA", StringComparison.Ordinal));
        Assert.Equal(43, data.GetProperty("reason_codes").GetArrayLength());
    }

    [Fact]
    public async Task CreditLines_AreSaved_AndShownWithTheirUtilisation()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrLines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await AddAccountAsync(world.Tenant);

        using var created = await client.PostAsJsonAsync(Lines, new { company_bank_account_id = account, facility_type = "SBF_RIBA", granted_limit_amount = 1000m, currency = "EUR", valid_from = Today.Day(), valid_to = Today.AddYears(1).Day() });
        var line = (await created.ReadJsonAsync()).GetProperty("data");
        var id = line.Id();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.Set<BankCreditLine>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == Guid.Parse(id));
            stored!.UtilizedAmount = 900m;
            var batch = new CollectionRemittanceBatch { CompanyBankAccountId = account, BankCreditLineId = stored.Id, BatchNumber = 1, RemittanceDate = Today, ExecutionDate = Today, Status = CollectionBatchStatuses.Submitted, TotalAmount = 1200m, AdvanceAmount = 900m };
            batch.AssignTenant(world.Tenant);
            _ = ctx.Set<CollectionRemittanceBatch>().Add(batch);
            return await ctx.SaveChangesAsync();
        });
        using var low = await client.PutAtAsync($"{Lines}/{id}", new { granted_limit_amount = 800m });
        using var updated = await client.PutAtAsync($"{Lines}/{id}", new { granted_limit_amount = 1200m, interest_rate_percentage = 4.5m });
        using var listed = await client.GetAtAsync($"{Lines}?bank_account_id={account}&facility_type=SBF_RIBA&active=true");
        using var dashboard = await client.GetAtAsync($"{Lines}/dashboard?bank_account_id={account}");
        using var other = await client.GetAtAsync($"{Lines}/dashboard?bank_account_id=nope");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((1000m, "GREEN", 80m), (line.GetProperty("available_amount").AsDecimal(), line.GetProperty("traffic_light").GetString(), line.GetProperty("advance_percentage").AsDecimal()));
        Assert.Equal("collection_remittances_limit_below_utilization", (await low.ReadJsonAsync()).RuleCode());
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((300m, 75m, "AMBER"), (changed.GetProperty("available_amount").AsDecimal(), changed.GetProperty("utilization_percentage").AsDecimal(), changed.GetProperty("traffic_light").GetString()));
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var bank = Assert.Single((await dashboard.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(("AMBER", 1), (bank.GetProperty("worst_traffic_light").GetString(), bank.GetProperty("active_batches").GetArrayLength()));
        Assert.Empty((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task CreditLines_RefuseInvalidForms()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrLineRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Lines, new { });
        using var invalid = await client.PostAsJsonAsync(Lines, new { company_bank_account_id = Guid.NewGuid(), facility_type = "X", granted_limit_amount = -1m, advance_percentage = 101m, currency = "USD", valid_from = Today.Day(), valid_to = Today.AddDays(-1).Day() });
        using var unknown = await client.PostAsJsonAsync(Lines, new { company_bank_account_id = Guid.NewGuid(), facility_type = "SBF_RIBA", granted_limit_amount = 1m, currency = "EUR" });
        using var fixedFields = await client.PutAtAsync($"{Lines}/{Guid.NewGuid()}", new { company_bank_account_id = Guid.NewGuid(), facility_type = "SBF_RIBA" });
        using var missing = await client.PutAtAsync($"{Lines}/{Guid.NewGuid()}", new { is_active = false });
        using var denied = await reader.PostAsJsonAsync(Lines, new { });

        (await empty.ReadJsonAsync()).AssertErrors("company_bank_account_id", "facility_type", "granted_limit_amount", "currency");
        (await invalid.ReadJsonAsync()).AssertErrors("facility_type", "granted_limit_amount", "advance_percentage", "currency", "valid_to");
        Assert.Equal("collection_remittances_bank_account_not_found", (await unknown.ReadJsonAsync()).RuleCode());
        (await fixedFields.ReadJsonAsync()).AssertErrors("company_bank_account_id", "facility_type");
        Assert.Equal("collection_remittances_credit_line_not_found", (await missing.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task EligibleInstallments_AreValidated_AndRemittedOnesDisappear()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrEligible");
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await AddAccountAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Incasso", ContactTypes.Customer, "IT", c =>
        {
            c.SetFiscalIdentifiers("IT01234567890", null, null, null);
            c.SetBanking(ItIban, null);
        });
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CR-1", Today, Today.AddDays(30), 1000m);
        var installment = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new InvoiceInstallment(invoice, 1, Today.AddDays(30), 1000m);
            row.AssignTenant(world.Tenant);
            _ = ctx.Set<InvoiceInstallment>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        var query = $"{Root}/eligible-installments?bank_account_id={account}&customer_id={customer}&batch_type=";

        using var riba = await client.GetAtAsync(query + "CBI_RIBA");
        using var debit = await client.GetAtAsync(query + "SEPA_SDD_PAIN_008");
        using var foreign = await client.GetAtAsync(query + "CH_LSV_PLUS");
        using var unknown = await client.GetAtAsync($"{Root}/eligible-installments?bank_account_id={Guid.NewGuid()}");
        using var otherMethod = await client.GetAtAsync($"{Root}/eligible-installments?payment_method=none");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var batch = new CollectionRemittanceBatch { CompanyBankAccountId = account, BatchNumber = 1, RemittanceDate = Today, ExecutionDate = Today };
            batch.AssignTenant(world.Tenant);
            var item = new CollectionRemittanceItem { BatchId = batch.Id, InstallmentId = installment, CustomerId = customer, Amount = 1000m, DueDate = Today };
            item.AssignTenant(world.Tenant);
            _ = ctx.Set<CollectionRemittanceBatch>().Add(batch);
            _ = ctx.Set<CollectionRemittanceItem>().Add(item);
            return await ctx.SaveChangesAsync();
        });
        using var after = await client.GetAtAsync(query + "CBI_RIBA");

        var row = Assert.Single((await riba.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.True(row.GetProperty("valid").GetBoolean());
        Assert.Equal(1000m, row.GetProperty("open_amount").AsDecimal());
        Assert.Equal(["missing_active_mandate", "scheme_not_sepa"], Errors(Assert.Single((await debit.ReadJsonAsync()).GetProperty("data").EnumerateArray())).Take(2));
        Assert.Equal("collection_remittances_unsupported_batch_for_country", (await foreign.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Empty((await otherMethod.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private static IEnumerable<string?> Errors(JsonElement row) => row.GetProperty("errors").EnumerateArray().Select(e => e.GetString());

    private Task<Guid> AddAccountAsync(Guid tenant) => factory.InGlobalScopeAsync(async ctx =>
    {
        var bank = new BankAccount("Banca", ItIban);
        bank.AssignTenant(tenant);
        _ = ctx.Set<BankAccount>().Add(bank);
        _ = await ctx.SaveChangesAsync();
        return bank.Id;
    });
}
