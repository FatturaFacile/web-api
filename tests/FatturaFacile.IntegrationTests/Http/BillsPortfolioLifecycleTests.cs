// <copyright file="BillsPortfolioLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Scans, forms, endorsement, collection, renewal and returns of the effects, and the protest cases.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class BillsPortfolioLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/bills-portfolio";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Scans_AreStoredReplacedAndDownloaded_AndTheFormIsPrinted()
    {
        var (world, client) = await StartAsync("BpScan");
        using var owner = client;
        var id = await RegisterAsync(client, world, "PAGHERO", "S-1", 1500.50m);
        var cheque = await RegisterAsync(client, world, "ASSEGNO_BANCARIO", "S-2", 10m);

        using var first = await client.PostAsync(Path($"effects/{id}/scans"), Scan("FRONT", "front.pdf"));
        using var second = await client.PostAsync(Path($"effects/{id}/scans"), Scan("FRONT", "new.png"));
        using var invalid = await client.PostAsync(Path($"effects/{id}/scans"), Scan("SIDE", "virus.exe"));
        using var empty = await client.PostAsync(Path($"effects/{id}/scans"), new MultipartFormDataContent { { new StringContent("BACK"), "side" } });
        using var unknown = await client.PostAsync(Path($"effects/{Guid.NewGuid()}/scans"), Scan("BACK", "a.jpg"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("side", "scan");
        (await empty.ReadJsonAsync()).AssertErrors("scan");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var scanId = (await second.DataAsync()).GetProperty("id").GetString();
        var shown = await DataAsync(client, $"effects/{id}");
        Assert.Equal((1, "new.png", "image/png"), (shown.GetProperty("attachments_count").GetInt32(), shown.GetProperty("attachments")[0].GetProperty("original_name").GetString(), shown.GetProperty("attachments")[0].GetProperty("mime_type").GetString()));

        using var download = await client.GetAsync(Path($"effects/{id}/scans/{scanId}"));
        using var foreign = await client.GetAsync(Path($"effects/{cheque}/scans/{scanId}"));
        using var form = await client.GetAsync(Path($"effects/{id}/form?language=de"));
        using var chequeForm = await client.GetAsync(Path($"effects/{cheque}/form"));
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound), (download.StatusCode, foreign.StatusCode));
        Assert.Equal("application/pdf", form.Content.Headers.ContentType?.MediaType);
        (await chequeForm.ReadJsonAsync()).AssertErrors("effect_type");
    }

    [Fact]
    public async Task Endorsement_OffsetsTheSupplier_AndAnUnpaidReturnReopensEverything()
    {
        var (world, client) = await StartAsync("BpEndorse");
        using var owner = client;
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente", ContactTypes.Customer);
        var supplier = await factory.AddContactAsync(world.Tenant, "Fornitore", ContactTypes.Supplier);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-E-1", Today, Today.AddDays(30), 122m);
        var installment = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new InvoiceInstallment(invoice, 1, Today.AddDays(30), 122m);
            row.AssignTenant(world.Tenant);
            _ = ctx.Set<InvoiceInstallment>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "BP-E-AP", Net = 100m, Posted = true });
        var item = (await DataAsync(client, $"supplier-open-items?supplier_id={supplier}"))[0].GetProperty("ap_open_item_id").GetString();
        using var created = await client.PostAsJsonAsync($"{Root}/effects", new { effect_type = "PAGHERO", effect_number = "E-1", issue_date = Day(Today), due_date = Day(Today.AddDays(30)), amount = 122m, customer_id = customer, allocations = new[] { new { invoice_installment_id = installment, amount = 122m } } });
        var id = (await created.DataAsync()).GetProperty("id").GetString();

        using var noSupplier = await client.PostAsJsonAsync($"{Root}/effects/{id}/endorse", new { });
        using var wrongParty = await client.PostAsJsonAsync($"{Root}/effects/{id}/endorse", new { supplier_id = customer });
        using var mismatch = await client.PostAsJsonAsync($"{Root}/effects/{id}/endorse", new { supplier_id = supplier, allocations = new[] { new { ap_open_item_id = item, amount = 10m } } });
        using var endorsed = await client.PostAsJsonAsync($"{Root}/effects/{id}/endorse", new { supplier_id = supplier, allocations = new[] { new { ap_open_item_id = item, amount = 122m } } });
        using var again = await client.PostAsJsonAsync($"{Root}/effects/{id}/endorse", new { supplier_id = supplier });

        (await noSupplier.ReadJsonAsync()).AssertErrors("supplier_id");
        (await wrongParty.ReadJsonAsync()).AssertErrors("supplier_id");
        (await mismatch.ReadJsonAsync()).AssertErrors("allocations");
        Assert.Equal(HttpStatusCode.OK, endorsed.StatusCode);
        Assert.Equal("GIRATO_A_FORNITORE", (await endorsed.DataAsync()).GetProperty("status").GetString());
        (await again.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(0, (await DataAsync(client, $"supplier-open-items?supplier_id={supplier}")).GetArrayLength());

        var body = new { kind = "INSOLUTO", reason = "No funds" };
        using var preview = await client.PostAsJsonAsync($"{Root}/effects/{id}/return-preview", body);
        using var registered = await client.PostAsJsonAsync($"{Root}/effects/{id}/return", body);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var figures = await preview.DataAsync();
        Assert.Equal((122m, true, true), (figures.GetProperty("reopened_receivable_amount").AsDecimal(), figures.GetProperty("supplier_items_reopened").GetBoolean(), figures.GetProperty("credit_block").GetBoolean()));
        Assert.True(figures.GetProperty("accounting").GetProperty("balanced").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);
        var dossier = await registered.DataAsync();
        Assert.Equal(("APERTO", true, 1), (dossier.GetProperty("recovery_status").GetString(), dossier.GetProperty("credit_block_applied").GetBoolean(), dossier.GetProperty("reopened_installment_ids").GetArrayLength()));
        Assert.Equal(122m, (await DataAsync(client, $"supplier-open-items?supplier_id={supplier}"))[0].GetProperty("open_amount").AsDecimal());
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.PortfolioUnpaidSource));
    }

    [Fact]
    public async Task Protest_IsRecharged_Followed_AndCollected()
    {
        var (world, client) = await StartAsync("BpProtest");
        using var owner = client;
        var bank = await factory.AddBankAccountAsync(world.Tenant, null);
        var id = await RegisterAsync(client, world, "PAGHERO", "P-1", 500m);
        var supplier = await factory.AddContactAsync(world.Tenant, "Fornitore P", ContactTypes.Supplier);
        using var endorsed = await client.PostAsJsonAsync($"{Root}/effects/{id}/endorse", new { supplier_id = supplier });

        using var invalid = await client.PostAsJsonAsync($"{Root}/effects/{id}/return", new { kind = "X", event_date = Day(Today.AddDays(1)), bank_fees_amount = -1m, bank_account_id = Guid.NewGuid() });
        using var recallCosts = await client.PostAsJsonAsync($"{Root}/effects/{id}/return", new { kind = "RICHIAMO", default_interest_amount = 1m });
        using var protestFees = await client.PostAsJsonAsync($"{Root}/effects/{id}/return", new { kind = "INSOLUTO", protest_fees_amount = 1m });
        using var registered = await client.PostAsJsonAsync($"{Root}/effects/{id}/return", new { kind = "PROTESTATO", bank_fees_amount = 10m, protest_fees_amount = 20m, default_interest_amount = 5m, notary_name = "Notaio" });

        (await invalid.ReadJsonAsync()).AssertErrors("kind", "event_date", "bank_fees_amount", "bank_account_id");
        (await recallCosts.ReadJsonAsync()).AssertErrors("protest_fees_amount");
        (await protestFees.ReadJsonAsync()).AssertErrors("protest_fees_amount");
        var dossierId = (await registered.DataAsync()).GetProperty("id").GetString();
        var listed = await DataAsync(client, $"dossiers?kind=PROTESTATO&recovery_status=APERTO&effect_id={id}");
        Assert.Equal(35m, listed[0].GetProperty("total_recharged_amount").AsDecimal());
        Assert.Equal(0, (await DataAsync(client, "dossiers?customer_id=nope")).GetArrayLength());

        using var recharged = await client.PostAsync(Path($"dossiers/{dossierId}/recharge"), null);
        using var twice = await client.PostAsync(Path($"dossiers/{dossierId}/recharge"), null);
        using var back = await client.PutAsJsonAsync($"{Root}/dossiers/{dossierId}", new { recovery_status = "APERTO" });
        using var legal = await client.PutAsJsonAsync($"{Root}/dossiers/{dossierId}", new { recovery_status = "IN_RECUPERO_LEGALE", notes = "Lawyer" });
        using var badStatus = await client.PutAsJsonAsync($"{Root}/dossiers/{dossierId}", new { recovery_status = "?" });
        using var missing = await client.GetAtAsync($"{Root}/dossiers/{Guid.NewGuid()}");
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.NotFound), (recharged.StatusCode, legal.StatusCode, missing.StatusCode));
        (await twice.ReadJsonAsync()).AssertErrors("recovery_status");
        (await back.ReadJsonAsync()).AssertErrors("recovery_status");
        (await badStatus.ReadJsonAsync()).AssertErrors("recovery_status");
        Assert.Equal("Notaio", (await DataAsync(client, $"dossiers/{dossierId}")).GetProperty("notary_name").GetString());
        Assert.Equal(1, await factory.InGlobalScopeAsync(ctx => ctx.Set<PenaltyDebitNote>().IgnoreQueryFilters().CountAsync(n => n.TenantId == world.Tenant)));

        using var noBank = await client.PostAsJsonAsync($"{Root}/effects/{id}/settle", new { settled_at = Day(Today.AddDays(1)) });
        using var settled = await client.PostAsJsonAsync($"{Root}/effects/{id}/settle", new { bank_account_id = bank });
        (await noBank.ReadJsonAsync()).AssertErrors("bank_account_id", "settled_at");
        Assert.Equal(HttpStatusCode.OK, settled.StatusCode);
        var effect = await settled.DataAsync();
        Assert.Equal(("INCASSATO", "CHIUSO"), (effect.GetProperty("status").GetString(), effect.GetProperty("dossiers")[0].GetProperty("recovery_status").GetString()));
    }

    [Fact]
    public async Task Renewal_AccruesInterest_AndCreatesTheNewBill()
    {
        var (world, client) = await StartAsync("BpRenew");
        using var owner = client;
        var bank = await factory.AddBankAccountAsync(world.Tenant, null);
        var id = await RegisterAsync(client, world, "PAGHERO", "R-1", 1000m);
        var cheque = await RegisterAsync(client, world, "ASSEGNO_CIRCOLARE", "R-2", 10m);
        var terms = new { new_due_date = Day(Today.AddDays(90)), interest_rate_percentage = 12m, deferral_days = 30, partial_payment_amount = 400m };

        using var preview = await client.PostAsJsonAsync($"{Root}/effects/{id}/renewal-preview", terms);
        using var invalid = await client.PostAsJsonAsync($"{Root}/effects/{id}/renewal-preview", new { new_due_date = Day(Today), interest_rate_percentage = 101m, deferral_days = 2000, renewed_at = Day(Today.AddDays(1)) });
        using var tooMuch = await client.PostAsJsonAsync($"{Root}/effects/{id}/renewal-preview", new { new_due_date = Day(Today.AddDays(90)), partial_payment_amount = 1001m });
        using var nothingLeft = await client.PostAsJsonAsync($"{Root}/effects/{id}/renewal-preview", new { new_due_date = Day(Today.AddDays(90)), partial_payment_amount = 1000m });
        using var noBank = await client.PostAsJsonAsync($"{Root}/effects/{id}/renew", terms);
        using var chequeRenewal = await client.PostAsJsonAsync($"{Root}/effects/{cheque}/renew", new { new_due_date = Day(Today.AddDays(90)) });
        using var renewed = await client.PostAsJsonAsync($"{Root}/effects/{id}/renew", new { new_due_date = Day(Today.AddDays(90)), interest_rate_percentage = 12m, deferral_days = 30, partial_payment_amount = 400m, bank_account_id = bank });

        var figures = await preview.DataAsync();
        Assert.Equal((600m, 6m, 606m), (figures.GetProperty("residual_amount").AsDecimal(), figures.GetProperty("interest_amount").AsDecimal(), figures.GetProperty("new_amount").AsDecimal()));
        (await invalid.ReadJsonAsync()).AssertErrors("new_due_date", "interest_rate_percentage", "deferral_days", "renewed_at");
        (await tooMuch.ReadJsonAsync()).AssertErrors("partial_payment_amount");
        (await nothingLeft.ReadJsonAsync()).AssertErrors("partial_payment_amount");
        (await noBank.ReadJsonAsync()).AssertErrors("bank_account_id");
        (await chequeRenewal.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.Created, renewed.StatusCode);
        var result = await renewed.DataAsync();
        Assert.Equal(("RINNOVATO", "R-1/R1", 606m), (result.GetProperty("original").GetProperty("status").GetString(), result.GetProperty("renewal").GetProperty("effect_number").GetString(), result.GetProperty("renewal").GetProperty("amount").AsDecimal()));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.PortfolioRenewalSource));

        var renewalId = result.GetProperty("renewal").GetProperty("id").GetString();
        using var collected = await client.PostAsJsonAsync($"{Root}/effects/{renewalId}/settle", new { bank_account_id = bank });
        Assert.Equal("INCASSATO", (await collected.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.PortfolioSettlementSource));
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Uri Path(string relative) => new($"{Root}/{relative}", UriKind.Relative);

    private static MultipartFormDataContent Scan(string side, string name) =>
        new() { { new StringContent(side), "side" }, { new ByteArrayContent([1, 2, 3]), "scan", name } };

    private static async Task<JsonElement> DataAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync($"{Root}/{path}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.DataAsync();
    }

    private async Task<string> RegisterAsync(HttpClient client, CatalogWorld world, string type, string number, decimal amount)
    {
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente " + number, ContactTypes.Customer);
        using var created = await client.PostAsJsonAsync($"{Root}/effects", new { effect_type = type, effect_number = number, issue_date = Day(Today), due_date = Day(Today.AddDays(30)), amount, customer_id = customer });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        return (await created.DataAsync()).GetProperty("id").GetString()!;
    }

    private async Task<(CatalogWorld World, HttpClient Client)> StartAsync(string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        return (world, await factory.CreateBearerClientAsync(world.OwnerEmail));
    }
}
