// <copyright file="BankPain001ExportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.Pain001TestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankPain001ExportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Export_BuildsTheCreditTransferFileOfTheInvoices()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainExport");
        _ = await factory.AddBankAccountAsync(world.Tenant, null);
        var first = await factory.AddPayableInvoiceAsync(world.Tenant, "F-1");
        var second = await factory.AddPayableInvoiceAsync(world.Tenant, "F-2", paid: 22m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { first, second } });
        var json = await response.ReadJsonAsync();

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Payment file generated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("03", "it", "EUR", 2, true, BankingTestSupport.Iban), (data.GetProperty("pain_version").GetString(), data.GetProperty("scheme").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("payments_count").GetInt32(), data.GetProperty("schema_valid").GetBoolean(), data.GetProperty("debtor_iban").GetString()));
        Assert.Equal(222m, data.GetProperty("total_amount").AsDecimal());
        var messageId = data.GetProperty("message_id").GetString();
        Assert.Equal($"pain.001.001.03-{messageId}.xml", data.GetProperty("filename").GetString());
        var xml = data.GetProperty("xml").GetString()!;
        Assert.Contains(SupplierIban, xml, StringComparison.Ordinal);
        Assert.Contains("<CtrlSum>222.00</CtrlSum>", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_HonoursTheVersionSchemeExecutionDateAndAccount()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainOptions");
        _ = await factory.AddBankAccountAsync(world.Tenant, null, isDefault: true);
        var chosen = await factory.AddBankAccountAsync(world.Tenant, null, "DE89370400440532013000", isDefault: false);
        var invoice = await factory.AddPayableInvoiceAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var date = DateTime.UtcNow.AddDays(3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        using var response = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { invoice }, version = "09", scheme = "ch", execution_date = date, bank_account_id = chosen });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("09", "ch", date, "DE89370400440532013000"), (data.GetProperty("pain_version").GetString(), data.GetProperty("scheme").GetString(), data.GetProperty("execution_date").GetString(), data.GetProperty("debtor_iban").GetString()));
        Assert.Contains("pain.001.001.09", data.GetProperty("xml").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_RejectsAnInvalidBodyWith422()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainInvalid");
        var invoice = await factory.AddPayableInvoiceAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(ExportPath, new { });
        using var none = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = Array.Empty<Guid>() });
        using var bad = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { invoice.ToString(), "x", invoice.ToString(), Guid.NewGuid().ToString() }, version = "05", scheme = "us", execution_date = "2020-01-01", bank_account_id = Guid.NewGuid() });
        using var types = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = "x", version = 9, scheme = 1, execution_date = "no", bank_account_id = "no" });

        Assert.All(new[] { empty, none, bad, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["invoice_ids"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Equal(["invoice_ids"], await UsTaxTestSupport.UsTaxErrorKeysAsync(none));
        Assert.Equal(["bank_account_id", "execution_date", "invoice_ids.1", "invoice_ids.2", "invoice_ids.3", "scheme", "version"], await UsTaxTestSupport.UsTaxErrorKeysAsync(bad));
        Assert.Equal(["bank_account_id", "execution_date", "invoice_ids", "scheme", "version"], await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
    }

    [Theory]
    [InlineData("no_iban", "supplier_iban_missing")]
    [InlineData("paid", "invoice_not_payable")]
    [InlineData("no_bank", "debtor_account_missing")]
    public async Task Export_RefusesWhatCannotBePaidWith422(string scenario, string code)
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainRefuse" + scenario.Replace("_", string.Empty, StringComparison.Ordinal));
        if (!string.Equals(scenario, "no_bank", StringComparison.Ordinal))
        {
            _ = await factory.AddBankAccountAsync(world.Tenant, null);
        }

        var invoice = scenario switch
        {
            "no_iban" => await factory.AddPayableInvoiceAsync(world.Tenant, iban: null),
            "paid" => await factory.AddPayableInvoiceAsync(world.Tenant, paid: 122m),
            _ => await factory.AddPayableInvoiceAsync(world.Tenant),
        };
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { invoice } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Export_OfAnotherTenantsInvoiceOrAccountIsRejectedWith422()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainTenant");
        var other = await factory.SeedPurchasesWorldAsync("BankPainTenantOther");
        _ = await factory.AddBankAccountAsync(world.Tenant, null);
        var theirInvoice = await factory.AddPayableInvoiceAsync(other.Tenant);
        var theirBank = await factory.AddBankAccountAsync(other.Tenant, null, "DE89370400440532013000");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invoice = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { theirInvoice } });
        var ownInvoice = await factory.AddPayableInvoiceAsync(world.Tenant, "F-9");
        using var bank = await client.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { ownInvoice }, bank_account_id = theirBank });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoice.StatusCode);
        Assert.Equal(["invoice_ids.0"], await UsTaxTestSupport.UsTaxErrorKeysAsync(invoice));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bank.StatusCode);
        Assert.Equal(["bank_account_id"], await UsTaxTestSupport.UsTaxErrorKeysAsync(bank));
    }

    [Fact]
    public async Task Export_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainIdem");
        _ = await factory.AddBankAccountAsync(world.Tenant, null);
        var invoice = await factory.AddPayableInvoiceAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "pain-" + Guid.NewGuid().ToString("N");
        var body = new { invoice_ids = new[] { invoice } };

        using var first = await client.PostIdempotentAsync(ExportPath, body, key);
        using var replay = await client.PostIdempotentAsync(ExportPath, body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("message_id").GetString(), (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("message_id").GetString());
    }

    [Fact]
    public async Task Export_WithoutTheTreasuryModuleOrAsAReader_IsForbidden()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPainAccess");
        var invoice = await factory.AddPayableInvoiceAsync(world.Tenant);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var asDenied = await denied.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { invoice } });
        using var asReader = await reader.PostAsJsonAsync(ExportPath, new { invoice_ids = new[] { invoice } });

        Assert.Equal(HttpStatusCode.Forbidden, asDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
        Assert.Equal(JsonValueKind.String, (await asDenied.ReadJsonAsync()).GetProperty("code").ValueKind);
    }
}
