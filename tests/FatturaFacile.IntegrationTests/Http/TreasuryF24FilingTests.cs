// <copyright file="TreasuryF24FilingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The electronic filing of an F24: Entratel export, submission, rejection, reopening, quietanza and the credit register.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryF24FilingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string F24 = "/api/v1/treasury/f24";
    private const string Delegations = F24 + "/delegations";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Flow_IsExportedRejectedReopenedAndSettled()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24File");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await SeedLedgerAsync(world.Tenant, client);
        var withholding = await AddWithholdingAsync(world.Tenant, 40m);
        _ = await client.PutAsJsonAsync(F24 + "/tax-credits", new { tax_code = "6002", reference_year = "2025", available_amount = 100 });
        var path = $"{Delegations}/{await CreateAsync(client, bank, withholding)}";

        using var early = await client.PostEmptyAsync(path + "/submit");
        using var exported = await client.PostEmptyAsync(path + "/export-entratel");
        using var flow = await client.GetAtAsync(path + "/download");
        using var submitted = await client.PostAsJsonAsync(path + "/submit", new { reference = "ENT-1" });
        using var again = await client.PostEmptyAsync(path + "/export-entratel");
        using var noReason = await client.PostAsJsonAsync(path + "/reject", new { });
        using var rejected = await client.PostAsJsonAsync(path + "/reject", new { reason = "Wrong code" });
        using var twice = await client.PostAsJsonAsync(path + "/reject", new { reason = "Wrong code" });
        using var reopened = await client.PostEmptyAsync(path + "/reopen");
        using var notRejected = await client.PostEmptyAsync(path + "/reopen");
        using var notExported = await QuietanzaAsync(client, path, receipt: null);
        using var reexported = await client.PostEmptyAsync(path + "/export-entratel");
        using var noReceipt = await client.GetAtAsync(path + "/quietanza/download");
        using var settled = await QuietanzaAsync(client, path, receipt: null);
        using var attached = await QuietanzaAsync(client, path, "receipt.pdf");
        using var download = await client.GetAtAsync(path + "/quietanza/download");
        using var credits = await client.GetAtAsync(F24 + "/tax-credits");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        var file = (await exported.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("generated", "entratel"), (Text(file, "status"), Text(file, "export_format")));
        Assert.EndsWith(".f24", Text(file, "entratel_file_name"), StringComparison.Ordinal);
        Assert.StartsWith("AFATTFACILE", await flow.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("ENT-1", Text((await submitted.ReadJsonAsync()).GetProperty("data"), "submission_reference"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal("rejected", Text((await rejected.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("treasury_f24_not_exported", (await twice.ReadJsonAsync()).RuleCode());
        Assert.Equal("draft", Text((await reopened.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("treasury_f24_not_rejected", (await notRejected.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notExported.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reexported.StatusCode);
        Assert.Equal("treasury_f24_no_receipt", (await noReceipt.ReadJsonAsync()).RuleCode());
        var done = (await settled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("settled", Text(done, "status"));
        Assert.NotNull(Text(done, "settlement_journal_id"));
        Assert.NotNull(Text(done, "compensation_journal_id"));
        Assert.Equal("receipt.pdf", Text((await attached.ReadJsonAsync()).GetProperty("data"), "quietanza_file_name"));
        Assert.Equal("%PDF-test", await download.Content.ReadAsStringAsync());
        Assert.Equal(70m, Number(Assert.Single((await credits.ReadJsonAsync()).GetProperty("data").EnumerateArray()), "remaining_amount"));
        var status = await factory.InGlobalScopeAsync(ctx => ctx.Set<WithholdingSettlement>().IgnoreQueryFilters().Where(s => s.Id == withholding).Select(s => s.Status).SingleAsync());
        Assert.Equal(WithholdingSettlementStatuses.Paid, status);
    }

    [Fact]
    public async Task Quietanza_NeedsItsFieldsAndTheLedgerAccounts()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24NoAcc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await SeedLedgerAsync(world.Tenant, client, configure: false);
        var path = $"{Delegations}/{await CreateAsync(client, bank, sourceId: null, credit: 0m)}";
        _ = await client.PostEmptyAsync(path + "/export-entratel");

        using var empty = await client.PostAsync(new Uri(path + "/quietanza", UriKind.Relative), new MultipartFormDataContent { { new StringContent("x"), "other" } });
        using var future = await QuietanzaAsync(client, path, "receipt.exe", Today.AddDays(2));
        using var unconfigured = await QuietanzaAsync(client, path, receipt: null);
        using var shown = await client.GetAtAsync(path);

        (await empty.ReadJsonAsync()).AssertErrors("quietanza_date", "quietanza_protocol");
        (await future.ReadJsonAsync()).AssertErrors("quietanza_date", "receipt");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfigured.StatusCode);
        Assert.Equal("generated", Text((await shown.ReadJsonAsync()).GetProperty("data"), "status"));
    }

    [Fact]
    public async Task TaxCredits_AreUpsertedAndNeverFallBelowTheUsedAmount()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24Credit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string url = F24 + "/tax-credits";

        using var invalid = await client.PutAsJsonAsync(url, new { tax_code = string.Empty, reference_year = "1899", available_amount = -1 });
        using var created = await client.PutAsJsonAsync(url, new { tax_code = " 6099 ", reference_year = "2025", available_amount = 50, origin = "Return" });
        using var updated = await client.PutAsJsonAsync(url, new { tax_code = "6099", reference_year = "2025", available_amount = 80 });
        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<F24TaxCredit>().IgnoreQueryFilters().Where(c => c.TenantId == world.Tenant).ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedAmount, 60m)));
        using var below = await client.PutAsJsonAsync(url, new { tax_code = "6099", reference_year = "2025", available_amount = 59 });

        (await invalid.ReadJsonAsync()).AssertErrors("tax_code", "reference_year", "available_amount");
        Assert.Equal(("6099", 50m), (Text((await created.ReadJsonAsync()).GetProperty("data"), "tax_code"), Number((await created.ReadJsonAsync()).GetProperty("data"), "remaining_amount")));
        var row = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((80m, "Return"), (Number(row, "available_amount"), Text(row, "origin")));
        Assert.Equal("treasury_f24_credit_below_used", (await below.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Filing_IsGuardedByModuleAndTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24FileA");
        var other = await factory.SeedPurchasesWorldAsync("TrF24FileB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{Delegations}/{await CreateAsync(owner, bank: null, sourceId: null, credit: 0m)}";

        using var cross = await stranger.PostEmptyAsync(path + "/export-entratel");
        using var crossReceipt = await stranger.GetAtAsync(path + "/quietanza/download");
        using var denied = await reader.PostEmptyAsync(path + "/reopen");
        using var noAccount = await owner.PostEmptyAsync(path + "/export-entratel");

        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (cross.StatusCode, crossReceipt.StatusCode));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        (await noAccount.ReadJsonAsync()).AssertErrors("bank_account_id");
    }

    private static string? Text(JsonElement row, string name) => row.GetProperty(name).GetString();

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).GetDecimal();

    private static async Task<HttpResponseMessage> QuietanzaAsync(HttpClient client, string path, string? receipt, DateOnly? date = null)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent((date ?? Today).Day()), "quietanza_date" },
            { new StringContent("Q-001"), "quietanza_protocol" },
        };
        if (receipt is not null)
        {
            form.Add(new ByteArrayContent("%PDF-test"u8.ToArray()), "receipt", receipt);
        }

        return await client.PostAsync(new Uri(path + "/quietanza", UriKind.Relative), form);
    }

    private static async Task<string> CreateAsync(HttpClient client, Guid? bank, Guid? sourceId, decimal credit = 30m)
    {
        var lines = new List<object>
        {
            new { section = "erario", tax_code = "1040", reference_year = "2026", debit_amount = 40m, source_type = sourceId is null ? null : "withholding_settlement", source_id = sourceId },
            new { section = "erario", tax_code = "2003", reference_year = "2025", debit_amount = 100m },
        };
        if (credit > 0m)
        {
            lines.Add(new { section = "erario", tax_code = "6002", reference_year = "2025", credit_amount = credit });
        }

        using var response = await client.PostAsJsonAsync(Delegations, new
        {
            bank_account_id = bank,
            taxpayer_fiscal_code = "RSSMRA80A01H501U",
            taxpayer_name = "Rossi",
            payment_date = Today.AddDays(5).Day(),
            lines,
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private async Task<Guid> SeedLedgerAsync(Guid tenant, HttpClient client, bool configure = true)
    {
        // The purchases world already has its fiscal periods, default posting accounts and parity rate.
        var bankLedger = await factory.AddLedgerAccountAsync(tenant, "1598", "asset");
        _ = await factory.AddLedgerAccountAsync(tenant, "2599", "liability");
        _ = await factory.AddLedgerAccountAsync(tenant, "1599", "asset");
        if (configure)
        {
            using var response = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new
            {
                ledger_defaults = new { f24_income_tax_payable_account_code = "2599", f24_withholding_payable_account_code = "2599", f24_tax_credit_account_code = "1599" },
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new BankAccount("F24 bank", "IT60X0542811101000000123456");
            account.Configure("EUR", bankLedger, isDefault: false, isActive: true);
            account.AssignTenant(tenant);
            _ = ctx.Set<BankAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
    }

    private Task<Guid> AddWithholdingAsync(Guid tenant, decimal amount) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var settlement = new WithholdingSettlement(Today.Year, Today.Month, "EUR");
            settlement.ApplyCalculation(amount, amount, null);
            settlement.AssignTenant(tenant);
            _ = ctx.Set<WithholdingSettlement>().Add(settlement);
            _ = await ctx.SaveChangesAsync();
            return settlement.Id;
        });
}
