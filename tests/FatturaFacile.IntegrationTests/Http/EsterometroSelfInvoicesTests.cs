// <copyright file="EsterometroSelfInvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The self-invoices of the esterometro module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EsterometroSelfInvoicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string SelfInvoices = EsterometroTestSupport.Root + "/self-invoices";

    /// <summary>A self-invoice is created from manual input, numbered, converted to euro and listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsCreatedManuallyAndListed()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroManual");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(SelfInvoices + "?include_xml=1", Manual("Berlin GmbH"));
        var invoice = await created.DataAsync(HttpStatusCode.Created);
        using var second = await client.PostJsonAsync(SelfInvoices, Manual("Hamburg GmbH"));
        var secondInvoice = await second.DataAsync(HttpStatusCode.Created);
        using var listed = await client.GetAtAsync(SelfInvoices);
        using var searched = await client.GetAtAsync(SelfInvoices + "?search=Hamburg&include_xml=true");
        using var none = await client.GetAtAsync(SelfInvoices + "?search=nothing-matches");

        var listBody = await listed.ReadJsonAsync();
        var searchBody = await searched.ReadJsonAsync();
        var noneBody = await none.ReadJsonAsync();
        Assert.Equal("TD17", invoice.GetProperty("document_type").GetString());
        Assert.Equal("DRAFT", invoice.GetProperty("status").GetString());
        Assert.Equal(1000m, invoice.GetProperty("taxable_amount_eur").AsDecimal());
        Assert.Equal(220m, invoice.GetProperty("vat_amount_eur").AsDecimal());
        Assert.Contains("<FatturaElettronica", invoice.GetProperty("xml_content").GetString(), StringComparison.Ordinal);
        Assert.Single(invoice.GetProperty("lines").EnumerateArray());
        Assert.NotEqual(invoice.GetProperty("document_number").GetString(), secondInvoice.GetProperty("document_number").GetString());
        Assert.Equal(2, listBody.GetProperty("data").GetArrayLength());
        Assert.False(listBody.GetProperty("data")[0].TryGetProperty("xml_content", out _));
        Assert.Equal(1, searchBody.GetProperty("data").GetArrayLength());
        Assert.Equal(0, noneBody.GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await factory.ReadSelfInvoicesAsync(world.Tenant)).Count);
    }

    /// <summary>A foreign currency invoice uses the supplied exchange rate.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_ConvertsForeignCurrencyWithTheSuppliedRate()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroFx");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(SelfInvoices, new
        {
            document_type = "TD17",
            integration_date = "2026-03-20",
            supplier_country_code = "US",
            supplier_name = "Acme Inc",
            supplier_vat_number = "US99999",
            supplier_address = new { street = "5th Avenue", postal_code = "10001", city = "New York", province = "NY" },
            original_invoice_number = "A-1",
            original_invoice_date = "2026-03-01",
            original_currency = "USD",
            exchange_rate = 0.5,
            notes = "dollars",
            lines = new[]
            {
                new { description = "Licence", quantity = 1, unit_price_original = 200, taxable_amount_original = 200, vat_rate = 22, deductibility_percent = 100 },
            },
        });
        var invoice = await created.DataAsync(HttpStatusCode.Created);

        Assert.Equal(100m, invoice.GetProperty("taxable_amount_eur").AsDecimal());
        Assert.Equal(22m, invoice.GetProperty("vat_amount_eur").AsDecimal());
        Assert.Equal("US", invoice.GetProperty("supplier_country_code").GetString());
        Assert.Equal("manual", invoice.GetProperty("exchange_rate_source").GetString());
    }

    /// <summary>The body of a self-invoice is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsValidated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(SelfInvoices, new { });
        using var invalid = await client.PostJsonAsync(SelfInvoices, new
        {
            document_type = "TD99",
            transaction_nature = "NOPE",
            regularization_trigger = "never",
            supplier_country_code = "GERMANY",
            original_currency = "EU",
            exchange_rate = -1,
            lines = new[] { new { description = string.Empty, quantity = 0, vat_rate = 500 } },
        });
        using var typed = await client.PostJsonAsync(SelfInvoices, new
        {
            document_type = new { },
            integration_date = "not-a-date",
            supplier_address = "street",
            lines = new[] { new { description = "x", quantity = "many", vat_rate = "high" } },
        });
        using var notArray = await client.PostJsonAsync(SelfInvoices, new { lines = "none" });

        var emptyBody = await empty.ReadJsonAsync();
        var invalidBody = await invalid.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("document_type") && emptyBody.HasError("integration_date") && emptyBody.HasError("lines"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidBody.HasError("document_type") && invalidBody.HasError("transaction_nature") && invalidBody.HasError("exchange_rate"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True(typedBody.HasError("document_type") && typedBody.HasError("integration_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        Assert.Empty(await factory.ReadSelfInvoicesAsync(world.Tenant));
    }

    /// <summary>A self-invoice is generated from a supplier invoice, and a second one is a conflict unless it is allowed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsGeneratedFromASupplierInvoice()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroPassive");
        var supplier = await factory.AddForeignSupplierAsync(world.Tenant, "DE", "Berlin GmbH");
        var passive = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, "DE-10");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{SelfInvoices}/from-passive/{passive}";

        using var generated = await client.PostJsonAsync(path + "?include_xml=1", new { notes = "auto", validate_and_reconcile = true });
        using var duplicate = await client.PostJsonAsync(path, new { });
        using var allowed = await client.PostJsonAsync(path, new { allow_duplicate = true, document_type = "TD17", vat_rate = 22, deductibility_percent = 100, override_reason = "manual choice", exchange_rate = 1, integration_date = "2026-03-31", include_xml = true });
        using var unknown = await client.PostJsonAsync($"{SelfInvoices}/from-passive/{Guid.NewGuid()}", new { });
        using var invalid = await client.PostJsonAsync(path, new { document_type = "TD99", vat_rate = "high", include_xml = "x" });
        using var withoutBody = await client.PostAsync(new Uri(path + "?allow=1", UriKind.Relative), content: null);

        var invoice = await generated.DataAsync(HttpStatusCode.Created);
        var allowedInvoice = await allowed.DataAsync(HttpStatusCode.Created);
        Assert.Equal("TD17", invoice.GetProperty("document_type").GetString());
        Assert.Equal(passive.ToString(), invoice.GetProperty("passive_invoice_id").GetString());
        Assert.Equal(1000m, invoice.GetProperty("taxable_amount_eur").AsDecimal());
        Assert.True(invoice.TryGetProperty("xml_content", out _));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.True(allowedInvoice.TryGetProperty("xml_content", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, withoutBody.StatusCode);
    }

    /// <summary>A same-party document (TD27) takes the supplier from the company itself.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_ForTheSameParty_UsesTheCompanyAsSupplier()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroSameParty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(SelfInvoices + "?include_xml=1", new
        {
            document_type = "TD27",
            integration_date = "2026-03-20",
            lines = new[] { new { description = "Own use", quantity = 2, unit_price_original = 50, taxable_amount_original = 100, vat_rate = 22 } },
        });
        var invoice = await created.DataAsync(HttpStatusCode.Created);

        Assert.Equal("IT", invoice.GetProperty("supplier_country_code").GetString());
        Assert.Equal("TD27", invoice.GetProperty("document_type").GetString());
    }

    /// <summary>A batch is sent one by one: missing identifiers are reported and the others go through.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BatchSend_ReportsEachSelfInvoice()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroBatch");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync(SelfInvoices, Manual("Berlin GmbH"));
        var invoice = (await created.DataAsync(HttpStatusCode.Created)).Id();
        const string path = SelfInvoices + "/batch-send";

        using var sent = await client.PostJsonAsync(path, new { ids = new[] { invoice, Guid.NewGuid().ToString() } });
        using var again = await client.PostJsonAsync(path, new { ids = new[] { invoice } });
        using var empty = await client.PostJsonAsync(path, new { });
        using var tooMany = await client.PostJsonAsync(path, new { ids = Enumerable.Range(0, 51).Select(_ => Guid.NewGuid().ToString()).ToArray() });
        using var invalid = await client.PostJsonAsync(path, new { ids = new[] { "not-a-uuid" } });
        using var typed = await client.PostJsonAsync(path, new { ids = "all" });

        var result = await sent.DataAsync();
        var failed = result.GetProperty("failed").EnumerateArray().ToList();
        Assert.Single(failed);
        Assert.Equal(1, result.GetProperty("sent_ids").GetArrayLength() + failed.Count - 1);
        Assert.NotEqual(HttpStatusCode.InternalServerError, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    /// <summary>The routes need a session and the module, writes need write access, and another company's rows stay hidden.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoices_AreProtectedAndTenantIsolated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroAccessInvoices");
        var foreign = await factory.SeedSdiWorldAsync("EsterometroForeign");
        var deniedEmail = await factory.AddEsterometroDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var theirs = await other.PostJsonAsync(SelfInvoices, Manual("Foreign GmbH"));

        using var unauthenticated = await anonymous.GetAtAsync(SelfInvoices);
        using var forbidden = await denied.GetAtAsync(SelfInvoices);
        using var forbiddenWrite = await denied.PostJsonAsync(SelfInvoices, Manual("X"));
        using var readOnly = await reader.PostJsonAsync(SelfInvoices, Manual("X"));
        using var readOnlyBatch = await reader.PostJsonAsync(SelfInvoices + "/batch-send", new { ids = new[] { Guid.NewGuid().ToString() } });
        using var readOnlyPassive = await reader.PostJsonAsync($"{SelfInvoices}/from-passive/{Guid.NewGuid()}", new { });
        using var read = await reader.GetAtAsync(SelfInvoices);
        using var mine = await owner.GetAtAsync(SelfInvoices);

        Assert.Equal(HttpStatusCode.Created, theirs.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyBatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyPassive.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(0, (await mine.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static object Manual(string supplier) => new
    {
        document_type = "TD17",
        integration_date = "2026-03-20",
        operation_date = "2026-03-15",
        receipt_date = "2026-03-16",
        supplier_country_code = "DE",
        supplier_name = supplier,
        supplier_vat_number = "DE123456789",

        // The file to SDI needs the seat of the supplier
        supplier_address = new { street = "Alexanderplatz 1", postal_code = "10178", city = "Berlin" },
        original_invoice_number = "INV-" + supplier,
        original_invoice_date = "2026-03-01",
        original_currency = "EUR",
        lines = new[]
        {
            new { description = "Consulting", quantity = 1, unit_price_original = 1000, taxable_amount_original = 1000, vat_rate = 22, deductibility_percent = 100 },
        },
    };
}
