// <copyright file="EsterometroSelfInvoiceLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The life of a self-invoice of the esterometro module (show, update, validate, reconcile, send, receipts, file), over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EsterometroSelfInvoiceLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string SelfInvoices = EsterometroTestSupport.Root + "/self-invoices";

    /// <summary>A self-invoice is shown with its lines and its history, and its file can be downloaded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsShownAndItsFileDownloaded()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");

        using var shown = await client.GetAtAsync($"{SelfInvoices}/{id}");
        using var file = await client.GetAtAsync($"{SelfInvoices}/{id}/xml");
        using var missing = await client.GetAtAsync($"{SelfInvoices}/{Guid.NewGuid()}");
        using var missingFile = await client.GetAtAsync($"{SelfInvoices}/{Guid.NewGuid()}/xml");

        var invoice = await shown.DataAsync();
        Assert.Contains("<FatturaElettronica", invoice.GetProperty("xml_content").GetString(), StringComparison.Ordinal);
        Assert.Single(invoice.GetProperty("lines").EnumerateArray());
        Assert.Equal("CREATED", invoice.GetProperty("sdi_logs")[0].GetProperty("event_type").GetString());
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("application/xml", file.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<FatturaElettronica", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingFile.StatusCode);
    }

    /// <summary>The master data changes, a new country is classified again and the file is rebuilt.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsUpdatedAndItsFileRebuilt()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");

        using var changed = await client.PutJsonAsync($"{SelfInvoices}/{id}?include_xml=1", new
        {
            supplier_name = "Hamburg GmbH",
            supplier_vat_number = "DE999999999",
            supplier_fiscal_code = (string?)null,
            supplier_address = new { street = "Hafenstrasse 1", postal_code = "20095", city = "Hamburg", province = "HH" },
            original_invoice_number = "INV-2",
            original_invoice_date = "2026-03-02",
            original_sdi_identifier = "SDI-1",
            override_reason = "supplier moved",
            recipient_code = "abcdefg",
            notes = "edited",
        });
        using var country = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { supplier_country_code = "us", document_type = "TD19" });
        using var sameParty = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { document_type = "TD27" });
        using var cleared = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { supplier_address = (string?)null });

        var invoice = await changed.DataAsync();
        Assert.Equal("Hamburg GmbH", invoice.GetProperty("supplier_name").GetString());
        Assert.Equal("ABCDEFG", invoice.GetProperty("recipient_code").GetString());
        Assert.Equal("Hafenstrasse 1", invoice.GetProperty("supplier_address").GetProperty("street").GetString());
        Assert.Contains("Hamburg GmbH", invoice.GetProperty("xml_content").GetString(), StringComparison.Ordinal);
        var moved = await country.DataAsync();
        Assert.Equal("US", moved.GetProperty("supplier_country_code").GetString());
        Assert.Equal("TD19", moved.GetProperty("document_type").GetString());
        var own = await sameParty.DataAsync();
        Assert.Equal("IT", own.GetProperty("supplier_country_code").GetString());
        Assert.Equal("TD27", own.GetProperty("document_type").GetString());
        var withoutAddress = await cleared.DataAsync();
        Assert.True(!withoutAddress.TryGetProperty("supplier_address", out var address) || address.ValueKind == JsonValueKind.Null);
    }

    /// <summary>The body of an update is validated and an unknown self-invoice is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoiceUpdate_IsValidated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroUpdateInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");

        using var invalid = await client.PutJsonAsync($"{SelfInvoices}/{id}", new
        {
            document_type = "TD99",
            supplier_name = string.Empty,
            supplier_country_code = "GERMANY",
            recipient_code = "short",
            notes = new string('x', 2001),
        });
        using var emptyCode = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { recipient_code = string.Empty });
        using var typed = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { original_invoice_date = "not-a-date", supplier_name = new { } });
        using var unknown = await client.PutJsonAsync($"{SelfInvoices}/{Guid.NewGuid()}", new { notes = "x" });

        var body = await invalid.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(body.HasError("document_type") && body.HasError("supplier_name") && body.HasError("supplier_country_code"));
        Assert.True(body.HasError("recipient_code") && body.HasError("notes"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyCode.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A self-invoice is validated, the VAT registers are posted once, and a posted self-invoice keeps its type.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsValidatedReconciledAndLocked()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");

        using var early = await client.PostJsonAsync($"{SelfInvoices}/{id}/reconcile-vat", new { });
        using var validated = await client.PostJsonAsync($"{SelfInvoices}/{id}/validate?reconcile_vat=0", new { });
        using var edited = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { notes = "after validation" });
        using var revalidated = await client.PostJsonAsync($"{SelfInvoices}/{id}/validate?include_xml=1", new { });
        using var reconciledAgain = await client.PostJsonAsync($"{SelfInvoices}/{id}/reconcile-vat", new { });
        using var retyped = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { document_type = "TD19" });
        using var renamed = await client.PutJsonAsync($"{SelfInvoices}/{id}", new { notes = "still editable" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        var first = await validated.DataAsync();
        Assert.Equal("VALIDATED", StatusOf(first));
        Assert.False(first.GetProperty("is_vat_reconciled").GetBoolean());
        Assert.Equal("DRAFT", StatusOf(await edited.DataAsync()));
        var second = await revalidated.DataAsync();
        Assert.Equal("VALIDATED", StatusOf(second));
        Assert.True(second.GetProperty("is_vat_reconciled").GetBoolean());
        Assert.True(second.TryGetProperty("xml_content", out _));
        Assert.True((await reconciledAgain.DataAsync()).GetProperty("is_vat_reconciled").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retyped.StatusCode);
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
    }

    /// <summary>A validated self-invoice is reconciled on its own when validation did not post the registers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsReconciledAfterValidation()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroReconcile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");
        using var validated = await client.PostJsonAsync($"{SelfInvoices}/{id}/validate?reconcile_vat=false", new { });
        _ = await validated.DataAsync();

        using var reconciled = await client.PostJsonAsync($"{SelfInvoices}/{id}/reconcile-vat?include_xml=true", new { });
        using var unknown = await client.PostJsonAsync($"{SelfInvoices}/{Guid.NewGuid()}/reconcile-vat", new { });

        var invoice = await reconciled.DataAsync();
        Assert.True(invoice.GetProperty("is_vat_reconciled").GetBoolean());
        Assert.NotNull(invoice.GetProperty("sales_vat_entry_id").GetString());
        Assert.Contains(invoice.GetProperty("sdi_logs").EnumerateArray(), l => string.Equals(l.GetProperty("event_type").GetString(), "VAT_RECONCILED", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A self-invoice is sent to SDI once, receipts are recorded, and a sent self-invoice is locked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_IsSentAndItsReceiptsRecorded()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroSend");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");
        var path = $"{SelfInvoices}/{id}";

        using var early = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "RC" });
        using var sent = await client.PostJsonAsync(path + "/send-sdi?include_xml=1", new { });
        using var again = await client.PostJsonAsync(path + "/send-sdi", new { });
        using var locked = await client.PutJsonAsync(path, new { notes = "too late" });
        using var revalidate = await client.PostJsonAsync(path + "/validate", new { });
        using var metadata = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "MT", raw_payload = "<metadata/>" });
        var dispatched = await sent.DataAsync();
        var identifier = dispatched.GetProperty("sdi_identificativo").GetString();
        using var stale = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "NS", sdi_identificativo = "another" });
        using var delivered = await client.PostJsonAsync(path + "/sdi-notification?include_xml=1", new { notification_type = "DT", sdi_identificativo = identifier });
        using var late = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "NS" });
        using var outcome = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "NEC1" });
        using var undelivered = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "MC" });
        using var unknown = await client.PostJsonAsync($"{SelfInvoices}/{Guid.NewGuid()}/send-sdi", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("SENT_TO_SDI", StatusOf(dispatched));
        Assert.False(string.IsNullOrEmpty(dispatched.GetProperty("sdi_identificativo").GetString()));
        Assert.True(dispatched.GetProperty("is_vat_reconciled").GetBoolean());
        Assert.NotEqual(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, revalidate.StatusCode);
        Assert.Equal("SENT_TO_SDI", StatusOf(await metadata.DataAsync()));
        var receipt = await delivered.DataAsync();
        Assert.Equal("DELIVERED_RC", StatusOf(receipt));
        Assert.Equal(identifier, receipt.GetProperty("sdi_identificativo").GetString());
        Assert.Equal("SENT_TO_SDI", StatusOf(await stale.DataAsync()));
        Assert.Equal("DELIVERED_RC", StatusOf(await late.DataAsync()));
        Assert.Equal("DELIVERED_RC", StatusOf(await outcome.DataAsync()));
        Assert.NotNull(receipt.GetProperty("delivered_at").GetString());
        Assert.Equal(HttpStatusCode.OK, undelivered.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A rejection receipt rejects the self-invoice, which can then be corrected and sent again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoice_RejectedBySdi_CanBeCorrectedAndSentAgain()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroReject");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");
        var path = $"{SelfInvoices}/{id}";
        using var sent = await client.PostJsonAsync(path + "/send-sdi", new { });
        _ = await sent.DataAsync();

        using var rejected = await client.PostJsonAsync(path + "/sdi-notification", new { notification_type = "NS", error_code = "00404", error_description = "Supplier VAT number is not valid" });
        using var corrected = await client.PutJsonAsync(path, new { supplier_vat_number = "DE111111111" });
        using var resent = await client.PostJsonAsync(path + "/send-sdi", new { });

        var invoice = await rejected.DataAsync();
        Assert.Equal("REJECTED_NS", StatusOf(invoice));
        Assert.Equal("00404", invoice.GetProperty("rejection_code").GetString());
        Assert.NotNull(invoice.GetProperty("rejected_at").GetString());
        Assert.Equal(HttpStatusCode.OK, corrected.StatusCode);
        Assert.Equal("SENT_TO_SDI", StatusOf(await resent.DataAsync()));
    }

    /// <summary>The body of a receipt is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SdiNotification_IsValidated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroReceiptInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Berlin GmbH");
        var path = $"{SelfInvoices}/{id}/sdi-notification";

        using var empty = await client.PostJsonAsync(path, new { });
        using var unknownType = await client.PostJsonAsync(path, new { notification_type = "XX" });
        using var tooLong = await client.PostJsonAsync(path, new { notification_type = "NS", sdi_identificativo = new string('1', 65), error_code = new string('E', 31), error_description = new string('d', 2001) });
        using var typed = await client.PostJsonAsync(path, new { notification_type = new { } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("notification_type"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        var long422 = await tooLong.ReadJsonAsync();
        Assert.True(long422.HasError("sdi_identificativo") && long422.HasError("error_code") && long422.HasError("error_description"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    /// <summary>The routes need the module, writes need write access, and another company's self-invoice is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoiceRoutes_AreProtectedAndTenantIsolated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroLifecycleAccess");
        var foreign = await factory.SeedSdiWorldAsync("EsterometroLifecycleForeign");
        var deniedEmail = await factory.AddEsterometroDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var theirs = await CreateAsync(other, "Foreign GmbH");
        var mine = await CreateAsync(owner, "Berlin GmbH");
        var own = $"{SelfInvoices}/{mine}";
        var foreignPath = $"{SelfInvoices}/{theirs}";

        using var unauthenticated = await anonymous.GetAtAsync(own);
        using var forbidden = await denied.GetAtAsync(own);
        using var forbiddenXml = await denied.GetAtAsync(own + "/xml");
        using var readShow = await reader.GetAtAsync(own);
        using var readXml = await reader.GetAtAsync(own + "/xml");
        using var readUpdate = await reader.PutJsonAsync(own, new { notes = "x" });
        using var readValidate = await reader.PostJsonAsync(own + "/validate", new { });
        using var readReconcile = await reader.PostJsonAsync(own + "/reconcile-vat", new { });
        using var readReceipt = await reader.PostJsonAsync(own + "/sdi-notification", new { notification_type = "RC" });
        using var readSend = await reader.PostJsonAsync(own + "/send-sdi", new { });
        using var showForeign = await owner.GetAtAsync(foreignPath);
        using var updateForeign = await owner.PutJsonAsync(foreignPath, new { notes = "x" });
        using var sendForeign = await owner.PostJsonAsync(foreignPath + "/send-sdi", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenXml.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readXml.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readValidate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readReconcile.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readReceipt.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readSend.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, showForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, updateForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, sendForeign.StatusCode);
    }

    /// <summary>Self-invoices of a year are numbered one after the other, with the prefix and the width of the settings.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SelfInvoiceNumbers_FollowTheSettingsAndNeverRepeat()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroNumbers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutJsonAsync(EsterometroTestSupport.Root + "/settings", new { numbering_prefix = "ZZ-", numbering_padding = 4 });
        _ = await saved.DataAsync();

        var numbers = new List<string>();
        for (var index = 0; index < 3; index++)
        {
            using var created = await client.PostJsonAsync(SelfInvoices, Manual("Berlin GmbH " + index.ToString(CultureInfo.InvariantCulture)));
            numbers.Add((await created.DataAsync(HttpStatusCode.Created)).GetProperty("document_number").GetString()!);
        }

        Assert.Equal(["ZZ-2026-0001", "ZZ-2026-0002", "ZZ-2026-0003"], numbers);
    }

    private static string StatusOf(JsonElement invoice) => invoice.GetProperty("status").GetString()!.ToUpperInvariant();

    private static async Task<string> CreateAsync(HttpClient client, string supplier)
    {
        using var created = await client.PostJsonAsync(SelfInvoices, Manual(supplier));
        return (await created.DataAsync(HttpStatusCode.Created)).Id();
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
