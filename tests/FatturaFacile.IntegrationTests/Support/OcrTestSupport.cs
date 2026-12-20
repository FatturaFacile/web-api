// <copyright file="OcrTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the document extraction HTTP tests.</summary>
public static class OcrTestSupport
{
    /// <summary>The route of the inbox.</summary>
    public const string Inbox = "/api/v1/ocr-inbox";

    /// <summary>The VAT number the invoice texts carry, as printed.</summary>
    public const string PrintedVat = "CHE-111.222.333";

    /// <summary>Gets an invoice text; the seed makes the file unique.</summary>
    /// <param name="seed">What makes the text unique.</param>
    /// <param name="marker">A word for the external engine of the tests.</param>
    /// <returns>The text.</returns>
    public static string InvoiceText(string seed, string marker = "") =>
        $"Fattura numero FA-2026-1 {marker}\nData 01.03.2026\nTotale CHF 122.00\n{PrintedVat}\nRef {seed}\n";

    /// <summary>Uploads a text file to the document manager.</summary>
    /// <param name="client">The signed in client.</param>
    /// <param name="text">The text of the file.</param>
    /// <param name="name">The file name.</param>
    /// <returns>The document.</returns>
    public static Task<Guid> UploadInvoiceTextAsync(this HttpClient client, string text, string name = "invoice.txt")
    {
        ArgumentNullException.ThrowIfNull(client);
        return UploadInvoiceTextCoreAsync(client, text, name);
    }

    /// <summary>Queues a document and returns the job.</summary>
    /// <param name="client">The signed in client.</param>
    /// <param name="document">The document.</param>
    /// <param name="category">The category, when not the default.</param>
    /// <returns>The job.</returns>
    public static Task<JsonElement> EnqueueAsync(this HttpClient client, Guid document, string? category = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return EnqueueCoreAsync(client, document, category);
    }

    /// <summary>Gets a reviewed document.</summary>
    /// <param name="vendor">The supplier.</param>
    /// <param name="gross">The gross amount.</param>
    /// <param name="category">The category.</param>
    /// <returns>The body.</returns>
    public static object Review(Guid? vendor = null, decimal gross = 122m, string? category = null) => new
    {
        category,
        vendor_id = vendor,
        header = new { number = "FA-1", issue_date = "2026-03-01", due_date = "2026-03-31", currency = "chf", qr_reference = "RF18" },
        totals = new { net = 100m, vat = 22m, gross },
        lines = new[] { new { description = "Item", quantity = 1, unit_price = 100m, net_amount = 100m, vat_rate = 22m, source_line_index = 0 } },
        purchase_order_ids = new[] { Guid.NewGuid() },
        match_override_reason = "checked",
    };

    /// <summary>Gives the supplier of a world a VAT number.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="supplier">The supplier.</param>
    /// <returns>A task.</returns>
    public static Task SetSupplierVatAsync(this ApiFactory factory, Guid supplier)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var contact = await db.Set<Contact>().IgnoreQueryFilters().SingleAsync(c => c.Id == supplier);
            contact.SetFiscalIdentifiers("CHE111222333", null, null, null);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads a job.</summary>
    /// <param name="client">The signed in client.</param>
    /// <param name="id">The job.</param>
    /// <returns>The detail.</returns>
    public static Task<JsonElement> ShowAsync(this HttpClient client, Guid id)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ShowCoreAsync(client, id);
    }

    /// <summary>Sets the engines of a company.</summary>
    /// <param name="client">The signed in client.</param>
    /// <param name="primary">The primary engine.</param>
    /// <param name="fallback">The fallback engine.</param>
    /// <param name="apiKey">The API key of the primary engine.</param>
    /// <returns>A task.</returns>
    public static Task SetEnginesAsync(this HttpClient client, string primary, string? fallback, string? apiKey = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SetEnginesCoreAsync(client, primary, fallback, apiKey);
    }

    /// <summary>Gets the inbound address of a company.</summary>
    /// <param name="client">The signed in client.</param>
    /// <returns>The address.</returns>
    public static Task<string> InboundAddressAsync(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return InboundAddressCoreAsync(client);
    }

    /// <summary>Signs and posts a call of the mail gateway.</summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="secret">The secret to sign with.</param>
    /// <param name="timestamp">The timestamp to sign and send, when any.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostWebhookAsync(this HttpClient client, string body, string secret = OcrExtractionFactory.Secret, string? timestamp = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostWebhookCoreAsync(client, body, secret, timestamp);
    }

    /// <summary>Gets a JSON body of an inbound e-mail.</summary>
    /// <param name="to">The recipient.</param>
    /// <param name="messageId">The message.</param>
    /// <param name="attachments">The attachments.</param>
    /// <returns>The JSON.</returns>
    public static string EmailBody(string to, string messageId, params (string Name, string? Type, string Content)[] attachments) =>
        JsonSerializer.Serialize(new
        {
            to,
            from = "supplier@mail.test",
            subject = "Invoice",
            message_id = messageId,
            attachments = attachments.Select(a => new { filename = a.Name, content_type = a.Type, content_base64 = a.Content }).ToArray(),
        });

    /// <summary>Encodes a text in base64.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The base64 text.</returns>
    public static string Base64(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

    /// <summary>Gets a small JPEG picture that can be embedded in a PDF file.</summary>
    /// <param name="seed">What makes the picture unique.</param>
    /// <returns>The bytes.</returns>
    public static byte[] Jpeg(byte seed) =>
    [
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x04, 0x00, 0x00,
        0xFF, 0xC0, 0x00, 0x11, 0x08, 0x00, 0x10, 0x00, 0x20, 0x03, 0x01, 0x22, 0x00, 0x02, 0x11, 0x01, 0x03, 0x11, 0x01,
        seed, 0xFF, 0xD9,
    ];

    /// <summary>Builds the form of a capture.</summary>
    /// <param name="files">The files with the name of their field.</param>
    /// <param name="fields">The text fields.</param>
    /// <returns>The form.</returns>
    public static MultipartFormDataContent CaptureForm(IEnumerable<(string Field, string Name, byte[] Content)> files, params (string Key, string Value)[] fields)
    {
        var form = new MultipartFormDataContent();
        foreach (var (field, name, content) in files)
        {
            var part = new ByteArrayContent(content);
            part.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            form.Add(part, field, name);
        }

        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        return form;
    }

    private static async Task<Guid> UploadInvoiceTextCoreAsync(HttpClient client, string text, string name)
    {
        using var response = await client.PostAsync(new Uri(DmsDocumentTestSupport.Documents, UriKind.Relative), DmsDocumentTestSupport.Form(name, Encoding.UTF8.GetBytes(text), ("title", name)));
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }

    private static async Task<JsonElement> EnqueueCoreAsync(HttpClient client, Guid document, string? category)
    {
        using var response = await client.PostAsJsonAsync(Inbox + "/documents", new { dms_document_id = document, document_category = category });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> ShowCoreAsync(HttpClient client, Guid id)
    {
        using var response = await client.GetAtAsync($"{Inbox}/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task SetEnginesCoreAsync(HttpClient client, string primary, string? fallback, string? apiKey)
    {
        var settings = apiKey is null ? null : new Dictionary<string, object> { [primary] = new { endpoint = "https://ocr.test", api_key = apiKey } };
        using var response = await client.PutAsJsonAsync(Inbox + "/configuration", new { primary_provider = primary, fallback_provider = fallback, provider_settings = settings });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<string> InboundAddressCoreAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync(Inbox + "/configuration");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("inbound_email_address").GetString()!;
    }

    private static async Task<HttpResponseMessage> PostWebhookCoreAsync(HttpClient client, string body, string secret, string? timestamp)
    {
        var signed = timestamp is null ? body : timestamp + "." + body;
        var signature = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(signed)));
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri("/api/v1/webhooks/inbound-email", UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("X-Signature", "sha256=" + signature);
        if (timestamp is not null)
        {
            request.Headers.Add("X-Timestamp", timestamp);
        }

        return await client.SendAsync(request);
    }
}
