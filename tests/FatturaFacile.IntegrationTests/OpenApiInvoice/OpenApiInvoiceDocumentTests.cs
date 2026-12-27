// <copyright file="OpenApiInvoiceDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>Receipts and invoices over HTTP, against a fake provider.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OpenApiInvoiceDocumentTests(OpenApiInvoiceApiFactory factory) : IClassFixture<OpenApiInvoiceApiFactory>
{
    private const string Root = "/api/v1/openapi-invoice";
    private const string Token = "sandbox-token-1234";
    private const string Xml = "<?xml version=\"1.0\"?><p:FatturaElettronica xmlns:p=\"urn:x\"><FatturaElettronicaHeader><DatiTrasmissione><CodiceDestinatario>ABC1234</CodiceDestinatario></DatiTrasmissione><CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>01234567890</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Alpha</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore></FatturaElettronicaHeader><FatturaElettronicaBody><DatiGenerali><DatiGeneraliDocumento><TipoDocumento>TD01</TipoDocumento><Divisa>EUR</Divisa><Data>2026-03-01</Data><Numero>A-1</Numero><ImportoTotaleDocumento>122.00</ImportoTotaleDocumento></DatiGeneraliDocumento></DatiGenerali></FatturaElettronicaBody></p:FatturaElettronica>";

    /// <summary>A receipt is issued, listed, read again, returned and voided, and stays inside its tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Receipts_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiReceiptA");
        var other = await factory.SeedCatalogWorldAsync("OaiReceiptB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var receipt = new
        {
            fiscal_id = "01234567890",
            cash_payment_amount = 12.2,
            items = new[] { new { quantity = 1, description = "Bread", unit_price = 10, vat_rate_code = "22" } },
        };

        using var invalid = await owner.PostJsonAsync($"{Root}/receipts/receipt", new { fiscal_id = "1" });
        using var forbidden = await reader.PostJsonAsync($"{Root}/receipts/receipt", receipt);
        using var unknownKind = await owner.GetAtAsync($"{Root}/receipts/ticket");
        var created = await DataAsync(await owner.PostJsonAsync($"{Root}/receipts/receipt", receipt), HttpStatusCode.Created);
        var path = $"{Root}/receipts/receipt/{created.GetProperty("id").GetGuid()}";
        var shown = await DataAsync(await owner.GetAtAsync(path));
        var refreshed = await DataAsync(await owner.PostJsonAsync($"{path}/refresh", new { }));
        using var otherKind = await owner.GetAtAsync($"{Root}/receipts/e-receipt/{created.GetProperty("id").GetGuid()}");
        using var hidden = await stranger.GetAtAsync(path);
        using var noItems = await owner.GetAtAsync($"{path}/returnable-items");
        var returned = await DataAsync(await owner.PatchJsonAsync($"{path}/return", new { items = new[] { new { id = "1", quantity = 1 } } }));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/receipts/receipt?type=sale,return&document_number=dcw"));
        var synced = await DataAsync(await owner.PostJsonAsync($"{Root}/receipts/receipt/sync", new { }));
        var voided = await DataAsync(await owner.DeleteAtAsync(path));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownKind.StatusCode);
        Assert.Equal("receipt", created.GetProperty("kind").GetString());
        Assert.Equal("12.20", created.GetProperty("total_amount").GetString());
        Assert.Equal("DCW-1", shown.GetProperty("document_number").GetString());
        Assert.Equal("ready", refreshed.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, otherKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noItems.StatusCode);
        Assert.False(returned.GetProperty("is_returnable").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(1, synced.GetProperty("updated").GetInt32());
        Assert.False(voided.GetProperty("is_voidable").GetBoolean());
    }

    /// <summary>An e-receipt lists its returnable items.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EReceipts_ListReturnableItems()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiEReceipt");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var receipt = new { fiscal_id = "01234567890", items = new[] { new { quantity = "1.000", description = "Bread", unit_price = "10.00", vat_rate_code = "22.00" } } };

        var created = await DataAsync(await owner.PostJsonAsync($"{Root}/receipts/e-receipt", receipt), HttpStatusCode.Created);
        var path = $"{Root}/receipts/e-receipt/{created.GetProperty("id").GetGuid()}";
        var items = await DataAsync(await owner.GetAtAsync($"{path}/returnable-items"));
        using var textId = await owner.PatchJsonAsync($"{path}/return", new { items = new[] { new { id = "x", quantity = 1 } } });

        Assert.Equal("e-receipt", created.GetProperty("kind").GetString());
        Assert.Equal(1, items.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, textId.StatusCode);
    }

    /// <summary>An invoice is validated, queued, transmitted by the worker and shown with its timeline.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ItalianInvoices_AreQueuedAndTransmitted()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiInvoiceA");
        var other = await factory.SeedCatalogWorldAsync("OaiInvoiceB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));

        var valid = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/validate", new { xml = Xml }));
        var refused = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/validate", new { xml = Xml.Replace("A-1", "REJECT", StringComparison.Ordinal) }));
        using var doctype = await owner.PostJsonAsync($"{Root}/invoices/italian", new { xml = "<!DOCTYPE x><x/>" });
        var queued = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/italian", new { xml = Xml, local_invoice_id = "L-1" }), HttpStatusCode.Accepted);
        var sent = await factory.Services.GetRequiredService<OaiTransmissionRunner>().RunAsync(CancellationToken.None);
        var again = await factory.Services.GetRequiredService<OaiTransmissionRunner>().RunAsync(CancellationToken.None);
        var path = $"{Root}/invoices/{queued.GetProperty("id").GetGuid()}";
        var shown = await DataAsync(await owner.GetAtAsync(path));
        var timeline = await DataAsync(await owner.GetAtAsync($"{path}/timeline"));
        using var hidden = await stranger.GetAtAsync(path);
        var immediate = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/italian", new { xml = Xml, signature_user = "signer", signature_password = "p" }), HttpStatusCode.Created);

        Assert.True(valid.GetProperty("valid").GetBoolean());
        Assert.Equal("A-1", valid.GetProperty("document").GetProperty("document_number").GetString());
        Assert.False(refused.GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, doctype.StatusCode);
        Assert.Equal("QUEUED", queued.GetProperty("state").GetString());
        Assert.Equal("IT01234567890", queued.GetProperty("fiscal_id").GetString());
        Assert.True(sent >= 1);
        Assert.Equal(0, again);
        Assert.Equal("NEW", shown.GetProperty("state").GetString());
        Assert.StartsWith("invoice-", shown.GetProperty("remote_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, shown.GetProperty("attempts").GetInt32());
        Assert.Equal(2, timeline.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("NEW", immediate.GetProperty("state").GetString());
        Assert.Equal("signer", factory.Provider.LastSignatureUser);
        Assert.Equal("application/xml", factory.Provider.LastContentType);
    }

    /// <summary>A foreign invoice is queued and the remote list is mirrored with its timeline.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ForeignInvoices_AreQueuedAndMirrored()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiInvoiceC");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var invoice = new
        {
            document_number = "FR-7",
            issue_date = "2026-03-04",
            total_amount_including_tax = 120,
            sender = new { name = "Alpha", vat_id = "FR123" },
            recipient = new { name = "Beta" },
            invoice_lines = new[] { new { description = "Work" } },
        };

        using var invalid = await owner.PostJsonAsync($"{Root}/invoices/WW/send", invoice);
        using var unknown = await owner.PostJsonAsync($"{Root}/invoices/IT/send", invoice);
        var queued = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/FR/send", invoice), HttpStatusCode.Accepted);
        _ = await factory.Services.GetRequiredService<OaiTransmissionRunner>().RunAsync(CancellationToken.None);
        var sent = await DataAsync(await owner.GetAtAsync($"{Root}/invoices/{queued.GetProperty("id").GetGuid()}"));
        factory.Provider.AddInvoice("IT", "remote-9", "RECEIVED");
        var first = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/sync", new { direction = new[] { "incoming" } }));
        var query = factory.Provider.LastQuery;
        var second = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/sync", new { }));
        using var badState = await owner.PostJsonAsync($"{Root}/invoices/sync", new { state = new[] { "QUEUED" } });
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/invoices?country=IT&state=RECEIVED&issue_from=2026-03-01&issue_to=2026-03-31"));
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/invoices/{listed[0].GetProperty("id").GetGuid()}"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("FR123", queued.GetProperty("fiscal_id").GetString());
        Assert.Equal("SENT", sent.GetProperty("state").GetString());
        Assert.Equal(1, first.GetProperty("created").GetInt32());
        Assert.Contains("direction%5B0%5D=incoming", query, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, second.GetProperty("updated").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badState.StatusCode);
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("RC", shown.GetProperty("external_status").GetString());
        Assert.False(shown.GetProperty("attachments")[0].TryGetProperty("downloadUrl", out _));
        Assert.Equal("a.pdf", shown.GetProperty("attachments")[0].GetProperty("fileName").GetString());
        Assert.Equal("Delivered", shown.GetProperty("events")[0].GetProperty("message").GetString());
    }

    /// <summary>A transmission that fails is marked and not sent again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transmission_Failure_IsNotRetried()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiInvoiceD");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var queued = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/italian", new { xml = Xml }), HttpStatusCode.Accepted);

        _ = await factory.Services.GetRequiredService<OaiTransmissionRunner>().RunAsync(CancellationToken.None);
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/invoices/{queued.GetProperty("id").GetGuid()}"));

        Assert.Equal("FAILED", shown.GetProperty("state").GetString());
        Assert.Equal("token_missing", shown.GetProperty("error_code").GetString());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
