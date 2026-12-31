// <copyright file="CollectionRemittanceBatchesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The life of a remittance: creation, files, submission, recall, settlement, unpaid returns and debit notes.</summary>
/// <param name="factory">The API host.</param>
public sealed class CollectionRemittanceBatchesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collection-remittances";
    private const string Batches = Root + "/remittances";
    private const string ItIban = "IT60X0542811101000000123456";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Remittance_IsCreated_Submitted_Recalled_Returned_AndSettled()
    {
        var (world, account, installments) = await SeedAsync("CrLife", 3);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var line = await client.PostAsJsonAsync(Root + "/credit-lines", new { company_bank_account_id = account, facility_type = "SBF_RIBA", granted_limit_amount = 10000m, interest_rate_percentage = 5m, commission_fee_amount = 2m, currency = "EUR" });
        var request = Request(account, "CBI_RIBA", installments, "SUBJECT_TO_COLLECTION");

        using var simulated = await client.PostAsJsonAsync(Batches + "/simulate", request);
        using var created = await client.PostAsJsonAsync(Batches, request);
        var batch = (await created.ReadJsonAsync()).GetProperty("data");
        var id = batch.Id();
        var items = batch.GetProperty("items").EnumerateArray().ToList();
        using var listed = await client.GetAtAsync($"{Batches}?status=FILE_GENERATED&batch_type=CBI_RIBA&bank_account_id={account}&from={Today.Day()}&to={Today.Day()}&accounting_mode=SUBJECT_TO_COLLECTION");
        using var downloaded = await client.GetAtAsync($"{Batches}/{id}/download");
        using var noFile = await client.GetAtAsync($"{Batches}/{id}/download?kind=assifact");
        using var regenerated = await client.PostAsJsonAsync($"{Batches}/{id}/generate-file", new { });
        using var submitted = await client.PostAsJsonAsync($"{Batches}/{id}/submit", new { });
        using var again = await client.PostAsJsonAsync($"{Batches}/{id}/submit", new { });
        using var recalled = await client.PostAsJsonAsync($"{Root}/remittance-items/{items[0].Id()}/recall", new { });
        using var preview = await client.PostAsJsonAsync(Root + "/unpaids/process", new { preview = true, entries = new[] { new { item_id = items[1].Id(), reason_code = "01", reason_source = "CBI" } } });
        using var unpaid = await client.PostAsJsonAsync(Root + "/unpaids/process", new { entries = new[] { new { item_id = items[1].Id(), reason_code = "AM04", bank_charges = 5m, penalty_rebill = 15m } } });
        using var settled = await client.PostAsJsonAsync(Batches + "/settle-matured", new { as_of = Today.AddDays(90).Day(), batch_id = id });
        using var shown = await client.GetAtAsync($"{Batches}/{id}");
        using var dashboard = await client.GetAtAsync($"{Root}/unpaids/dashboard?reason_code=AM04&per_page=10");

        Assert.Equal(HttpStatusCode.Created, line.StatusCode);
        Assert.True((await simulated.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("FILE_GENERATED", 2400m), (batch.GetProperty("status").GetString(), batch.GetProperty("advance_amount").AsDecimal()));
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Contains("RIBA", await downloaded.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, regenerated.StatusCode);
        Assert.Equal("SUBMITTED_TO_BANK", (await submitted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("collection_remittances_batch_not_submittable", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal("RECALLED", (await recalled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var previewed = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1, 0), (previewed.GetProperty("matched").GetArrayLength(), previewed.GetProperty("processed").GetArrayLength()));
        var processed = Assert.Single((await unpaid.ReadJsonAsync()).GetProperty("data").GetProperty("processed").EnumerateArray());
        Assert.Equal(1, (await settled.ReadJsonAsync()).GetProperty("data").GetProperty("items").GetInt32());
        Assert.Equal("CLOSED_WITH_UNPAIDS", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(1, (await dashboard.ReadJsonAsync()).GetProperty("data").GetProperty("kpis").GetProperty("unpaid_count").GetInt32());

        var note = processed.GetProperty("penalty_debit_note_id").GetString();
        using var early = await client.PostAsJsonAsync($"{Root}/penalty-notes/{note}/mark-paid", new { });
        using var issued = await client.PostAsJsonAsync($"{Root}/penalty-notes/{note}/issue", new { });
        using var twice = await client.PostAsJsonAsync($"{Root}/penalty-notes/{note}/issue", new { });
        using var paid = await client.PostAsJsonAsync($"{Root}/penalty-notes/{note}/mark-paid", new { });
        Assert.Equal("collection_remittances_penalty_note_invalid_status", (await early.ReadJsonAsync()).RuleCode());
        Assert.Equal("ISSUED", (await issued.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal("PAID", (await paid.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Factoring_IsCreated_AndItsReturnFileHasNoRecourse()
    {
        var (world, account, installments) = await SeedAsync("CrFactor", 1);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var line = await client.PostAsJsonAsync(Root + "/credit-lines", new { company_bank_account_id = account, facility_type = "FACTORING_PRO_SOLUTO", granted_limit_amount = 10000m, commission_fee_amount = 10m, currency = "EUR" });

        using var created = await client.PostAsJsonAsync(Batches + "/advance-factoring", new { company_bank_account_id = account, batch_type = "FACTORING_PRO_SOLUTO", installment_ids = installments, remittance_date = Today.Day(), execution_date = Today.Day(), factor_name = "Factor" });
        var batch = (await created.ReadJsonAsync()).GetProperty("data");
        var item = batch.GetProperty("items")[0];
        using var recall = await client.PostAsJsonAsync($"{Root}/remittance-items/{item.Id()}/recall", new { });
        using var form = new MultipartFormDataContent
        {
            { new StringContent("camt054"), "format" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes($"<Document><BkToCstmrDbtCdtNtfctn><Ntry><TxDtls><Refs><EndToEndId>{item.GetProperty("end_to_end_id").GetString()}</EndToEndId></Refs><RtrInf><Rsn><Cd>AM04</Cd></Rsn></RtrInf></TxDtls></Ntry></BkToCstmrDbtCdtNtfctn></Document>")), "file", "r.xml" },
        };
        using var returned = await client.PostAsync(new Uri(Root + "/unpaids/process", UriKind.Relative), form);
        using var assifact = await client.GetAtAsync($"{Batches}/{batch.Id()}/download?kind=assifact");
        using var settled = await client.PostAsJsonAsync(Batches + "/settle-matured", new { as_of = Today.AddDays(90).Day() });

        Assert.Equal(HttpStatusCode.Created, line.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("collection_remittances_pro_soluto_no_recourse", (await recall.ReadJsonAsync()).RuleCode());
        var unmatched = Assert.Single((await returned.ReadJsonAsync()).GetProperty("data").GetProperty("unmatched").EnumerateArray());
        Assert.Equal("pro_soluto_no_recourse", unmatched.GetProperty("reason").GetString());
        Assert.Equal(HttpStatusCode.OK, assifact.StatusCode);
        Assert.Equal(1, (await settled.ReadJsonAsync()).GetProperty("data").GetProperty("items").GetInt32());
    }

    [Fact]
    public async Task Forms_RefuseInvalidRequests()
    {
        var (world, account, installments) = await SeedAsync("CrRules", 1);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Batches, new { });
        using var factoring = await client.PostAsJsonAsync(Batches + "/advance-factoring", new { batch_type = "CBI_RIBA" });
        using var mode = await client.PostAsJsonAsync(Batches, Request(account, "CBI_RIBA", installments, "PRO_SOLUTO"));
        using var debit = await client.PostAsJsonAsync(Batches, Request(account, "SEPA_SDD_PAIN_008", installments, null));
        using var noLine = await client.PostAsJsonAsync(Batches, Request(account, "CBI_RIBA", installments, "SUBJECT_TO_COLLECTION"));
        using var gone = await client.PostAsJsonAsync(Batches, Request(account, "CBI_RIBA", [Guid.NewGuid()], null));
        using var missing = await client.GetAtAsync($"{Batches}/{Guid.NewGuid()}");
        using var nothing = await client.PostAsJsonAsync(Root + "/unpaids/process", new { });
        using var unknownItem = await client.PostAsJsonAsync(Root + "/unpaids/process", new { entries = new[] { new { end_to_end_id = "x", reason_code = "AM04" } } });
        using var unknownNote = await client.PostAsJsonAsync($"{Root}/penalty-notes/{Guid.NewGuid()}/issue", new { });
        using var denied = await reader.PostAsJsonAsync(Batches, new { });

        (await empty.ReadJsonAsync()).AssertErrors("company_bank_account_id", "batch_type", "installment_ids", "remittance_date", "execution_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, factoring.StatusCode);
        Assert.Equal("collection_remittances_invalid_accounting_mode", (await mode.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_remittance_validation_failed", (await debit.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_credit_line_missing", (await noLine.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_installment_not_eligible", (await gone.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        (await nothing.ReadJsonAsync()).AssertErrors("file");
        Assert.Equal(HttpStatusCode.NotFound, unknownItem.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownNote.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private static object Request(Guid account, string type, IReadOnlyList<Guid> installments, string? mode) =>
        new { company_bank_account_id = account, batch_type = type, accounting_mode = mode, installment_ids = installments, remittance_date = Today.Day(), execution_date = Today.Day() };

    private async Task<(PurchasesWorld World, Guid Account, List<Guid> Installments)> SeedAsync(string name, int count)
    {
        var world = await factory.SeedPurchasesWorldAsync(name);

        // The collection instruments of the tests (Ri.Ba., Assifact) are those of an Italian company
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, Today.Year, Today.Year + 1);
        var account = await factory.InGlobalScopeAsync(async ctx =>
        {
            var bank = new BankAccount("Banca", ItIban);
            bank.AssignTenant(world.Tenant);
            _ = ctx.Set<BankAccount>().Add(bank);
            _ = await ctx.SaveChangesAsync();
            return bank.Id;
        });
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Incasso", ContactTypes.Customer, "IT", c =>
        {
            c.SetFiscalIdentifiers("IT01234567890", null, null, null);
            c.SetBanking(ItIban, null);
        });
        List<Guid> installments = [];
        for (var index = 1; index <= count; index++)
        {
            var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"INV-{name}-{index}"), Today, Today.AddDays(30), 1000m);
            installments.Add(await factory.InGlobalScopeAsync(async ctx =>
            {
                var row = new InvoiceInstallment(invoice, 1, Today.AddDays(30), 1000m);
                row.AssignTenant(world.Tenant);
                _ = ctx.Set<InvoiceInstallment>().Add(row);
                _ = await ctx.SaveChangesAsync();
                return row.Id;
            }));
        }

        return (world, account, installments);
    }
}
