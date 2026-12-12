// <copyright file="BillsPortfolioEffectsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Registering, listing and editing the effects of the bills portfolio, and the schedule items they cover.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class BillsPortfolioEffectsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/bills-portfolio";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Receivable_CoversInstallments_PostsTheRegistration_AndCanBeEdited()
    {
        var (world, client) = await StartAsync("BpReceivable");
        using var owner = client;
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Uno", ContactTypes.Customer);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-BP-1", Today, Today.AddDays(30), 1000m, paid: 100m);
        var first = await AddInstallmentAsync(world.Tenant, invoice, 1, Today.AddDays(30), 600m);
        var second = await AddInstallmentAsync(world.Tenant, invoice, 2, Today.AddDays(60), 400m);
        var eligible = await DataAsync(client, $"{Root}/eligible-installments?customer_id={customer}&currency=EUR&due_from={Day(Today)}&due_to={Day(Today.AddDays(45))}");
        Assert.Equal((1, 500m), (eligible.GetArrayLength(), eligible[0].GetProperty("open_amount").AsDecimal()));

        using var created = await client.PostAsJsonAsync($"{Root}/effects", new
        {
            effect_type = "PAGHERO",
            effect_number = "PG-1",
            issue_date = Day(Today),
            due_date = Day(Today.AddDays(90)),
            amount = 900m,
            customer_id = customer,
            drawee_name = "Cliente Uno",
            allocations = new[] { new { invoice_installment_id = first, amount = 500m }, new { invoice_installment_id = second, amount = 400m } },
        });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var effect = await created.DataAsync();
        var id = effect.GetProperty("id").GetString();
        Assert.Equal(("EF-" + Today.Year.ToString(CultureInfo.InvariantCulture) + "-000001", "ATTIVO", "IN_PORTAFOGLIO"), (effect.GetProperty("protocol_number").GetString(), effect.GetProperty("direction").GetString(), effect.GetProperty("status").GetString()));
        Assert.Equal((2, 1), (effect.GetProperty("allocations").GetArrayLength(), effect.GetProperty("events").GetArrayLength()));
        Assert.NotEqual(JsonValueKind.Null, effect.GetProperty("registration_journal_entry_id").ValueKind);
        Assert.Equal(0, (await DataAsync(client, $"{Root}/eligible-installments?customer_id={customer}")).GetArrayLength());

        using var updated = await client.PutAsJsonAsync($"{Root}/effects/{id}", new { notes = "Checked", abi = "12345", stamp_duty_declared = 1000m });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var changed = await updated.DataAsync();
        Assert.Equal(("Checked", "12345", "Cliente Uno"), (changed.GetProperty("notes").GetString(), changed.GetProperty("abi").GetString(), changed.GetProperty("drawee_name").GetString()));

        var shown = await DataAsync(client, $"{Root}/effects/{id}");
        Assert.Equal("Cliente Uno", shown.GetProperty("customer").GetProperty("name").GetString());
        var listed = await DataAsync(client, $"{Root}/effects?status=IN_PORTAFOGLIO,PAGATO&effect_type=PAGHERO&direction=ATTIVO&customer_id={customer}&due_from={Day(Today)}&due_to={Day(Today.AddDays(120))}&q=pg-");
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(0, (await DataAsync(client, $"{Root}/effects?customer_id=nope&supplier_id=nope&bank_account_id=nope&stamp_status=REGOLARE")).GetArrayLength());
        using var values = await client.GetAtAsync($"{Root}/effects?grid_values=status");
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Register_RefusesInvalidBodiesAndAllocations()
    {
        var (world, client) = await StartAsync("BpInvalid");
        using var owner = client;
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Due", ContactTypes.Customer);
        var other = await factory.AddContactAsync(world.Tenant, "Cliente Tre", ContactTypes.Customer);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-BP-2", Today, Today.AddDays(30), 100m);
        var installment = await AddInstallmentAsync(world.Tenant, invoice, 1, Today.AddDays(30), 100m);
        var single = new[] { new { invoice_installment_id = installment, amount = 100m } };
        var twice = new[] { new { invoice_installment_id = installment, amount = 10m }, new { invoice_installment_id = installment, amount = 10m } };
        var above = new[] { new { invoice_installment_id = installment, amount = 101m } };
        var unknown = new[] { new { invoice_installment_id = Guid.NewGuid(), amount = 1m } };

        using var empty = await client.PostAsJsonAsync($"{Root}/effects", new { });
        using var invalid = await client.PostAsJsonAsync($"{Root}/effects", new { effect_type = "CAMBIALE_PASSIVA", effect_number = "X", issue_date = Day(Today), due_date = Day(Today.AddDays(-1)), received_on = Day(Today.AddDays(2)), amount = 0, currency = "USD", customer_id = customer, value_days = 31, abi = "1", bic = "x", bank_account_id = Guid.NewGuid(), allocations = single });
        using var noParty = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-0", Guid.NewGuid(), 10m, null));
        using var duplicated = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-1", customer, 200m, twice));
        using var overEffect = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-2", customer, 50m, single));
        using var overOpen = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-3", customer, 200m, above));
        using var notOpen = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-4", customer, 200m, unknown));
        using var mismatch = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-5", other, 200m, single));
        using var accepted = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-6", customer, 100m, null));
        using var again = await client.PostAsJsonAsync($"{Root}/effects", Bill("N-6", customer, 100m, null));
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/effects", Bill("N-7", customer, 100m, null));
        using var missing = await client.GetAtAsync($"{Root}/effects/{Guid.NewGuid()}");
        using var missingUpdate = await client.PutAsJsonAsync($"{Root}/effects/{Guid.NewGuid()}", new { notes = "x" });

        (await empty.ReadJsonAsync()).AssertErrors("effect_type", "effect_number", "issue_date", "due_date", "amount", "customer_id");
        (await invalid.ReadJsonAsync()).AssertErrors("due_date", "received_on", "amount", "currency", "value_days", "abi", "bic", "bank_account_id", "supplier_id", "customer_id", "allocations.0.ap_open_item_id", "allocations.0.invoice_installment_id");
        (await noParty.ReadJsonAsync()).AssertErrors("customer_id");
        (await duplicated.ReadJsonAsync()).AssertErrors("allocations");
        (await overEffect.ReadJsonAsync()).AssertErrors("allocations");
        (await overOpen.ReadJsonAsync()).AssertErrors("allocations");
        (await notOpen.ReadJsonAsync()).AssertErrors("allocations");
        (await mismatch.ReadJsonAsync()).AssertErrors("allocations");
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        (await again.ReadJsonAsync()).AssertErrors("effect_number");
        Assert.Equal<HttpStatusCode>([HttpStatusCode.Forbidden, HttpStatusCode.NotFound, HttpStatusCode.NotFound], [forbidden.StatusCode, missing.StatusCode, missingUpdate.StatusCode]);
    }

    [Fact]
    public async Task PayableBill_OffsetsTheSupplierOpenItem()
    {
        var (world, client) = await StartAsync("BpPayable");
        using var owner = client;
        var supplier = await factory.AddContactAsync(world.Tenant, "Fornitore Uno", ContactTypes.Supplier);
        var other = await factory.AddContactAsync(world.Tenant, "Fornitore Due", ContactTypes.Supplier);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "BP-AP-1", Net = 100m, Posted = true });
        var open = await DataAsync(client, $"{Root}/supplier-open-items?supplier_id={supplier}");
        var item = open[0].GetProperty("ap_open_item_id").GetString();
        Assert.Equal(122m, open[0].GetProperty("open_amount").AsDecimal());
        Assert.Equal(0, (await DataAsync(client, $"{Root}/supplier-open-items?supplier_id=nope")).GetArrayLength());

        using var wrongSupplier = await client.PostAsJsonAsync($"{Root}/effects", Payable("PB-0", other, "EUR", item, 10m));
        using var wrongCurrency = await client.PostAsJsonAsync($"{Root}/effects", Payable("PB-1", supplier, "CHF", item, 10m));
        using var tooMuch = await client.PostAsJsonAsync($"{Root}/effects", Payable("PB-2", supplier, "EUR", item, 123m));
        using var unknown = await client.PostAsJsonAsync($"{Root}/effects", Payable("PB-3", supplier, "EUR", Guid.NewGuid().ToString(), 10m));
        using var paid = await client.PostAsJsonAsync($"{Root}/effects", Payable("PB-4", supplier, "EUR", item, 50m));

        (await wrongSupplier.ReadJsonAsync()).AssertErrors("allocations");
        (await wrongCurrency.ReadJsonAsync()).AssertErrors("allocations");
        (await tooMuch.ReadJsonAsync()).AssertErrors("allocations");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, paid.StatusCode);
        Assert.Equal("PASSIVO", (await paid.DataAsync()).GetProperty("direction").GetString());
        var after = await DataAsync(client, $"{Root}/supplier-open-items?supplier_id={supplier}");
        Assert.Equal(72m, after[0].GetProperty("open_amount").AsDecimal());
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static object Bill(string number, Guid customer, decimal amount, object? allocations) =>
        new { effect_type = "PAGHERO", effect_number = number, issue_date = Day(Today), due_date = Day(Today.AddDays(30)), amount, customer_id = customer, allocations };

    private static object Payable(string number, Guid supplier, string currency, string? item, decimal amount) =>
        new
        {
            effect_type = "CAMBIALE_PASSIVA",
            effect_number = number,
            issue_date = Day(Today),
            due_date = Day(Today.AddDays(30)),
            amount = 200m,
            currency,
            supplier_id = supplier,
            allocations = new[] { new { ap_open_item_id = item, amount } },
        };

    private static async Task<JsonElement> DataAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.DataAsync();
    }

    private async Task<(CatalogWorld World, HttpClient Client)> StartAsync(string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        return (world, await factory.CreateBearerClientAsync(world.OwnerEmail));
    }

    private Task<Guid> AddInstallmentAsync(Guid tenant, Guid invoice, int sequence, DateOnly due, decimal amount) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var installment = new InvoiceInstallment(invoice, sequence, due, amount);
            installment.AssignTenant(tenant);
            _ = ctx.Set<InvoiceInstallment>().Add(installment);
            _ = await ctx.SaveChangesAsync();
            return installment.Id;
        });
}
