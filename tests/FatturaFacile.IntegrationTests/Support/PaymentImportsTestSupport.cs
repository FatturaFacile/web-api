// <copyright file="PaymentImportsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the payment import HTTP tests: a small camt.053 builder and the multipart upload.
/// </summary>
public static class PaymentImportsTestSupport
{
    public const string Root = "/api/v1/sales/payment-imports";

    public static string BuildCamt(params CamtEntry[] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.08";
        var statement = new XElement(ns + "Stmt", entries.Select(entry => ToElement(ns, entry)));
        var document = new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement(ns + "Document", new XElement(ns + "BkToCstmrStmt", statement)));
        return document.Declaration + Environment.NewLine + document.Root;
    }

    public static Task<HttpResponseMessage> UploadImportAsync(this HttpClient client, string content, string fileName = "statement.xml", string field = "file")
    {
        ArgumentNullException.ThrowIfNull(client);
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
        form.Add(file, field, fileName);
        return client.PostAsync(new Uri(Root, UriKind.Relative), form);
    }

    public static Task<HttpResponseMessage> UploadIdempotentAsync(this HttpClient client, string content, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        form.Add(file, "file", "statement.xml");
        var request = new HttpRequestMessage(HttpMethod.Post, Root) { Content = form };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    public static Task<JsonElement> ImportAsync(this HttpClient client, params CamtEntry[] entries)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ImportCoreAsync(client, BuildCamt(entries));
    }

    public static string FirstLineId(this JsonElement import, string status)
    {
        foreach (var line in import.GetProperty("lines").EnumerateArray())
        {
            if (string.Equals(line.GetProperty("status").GetString(), status, StringComparison.Ordinal))
            {
                return line.Id();
            }
        }

        throw new InvalidOperationException("No line with status " + status);
    }

    private static XElement ToElement(XNamespace ns, CamtEntry entry) =>
        new(
            ns + "Ntry",
            new XElement(ns + "Amt", new XAttribute("Ccy", entry.Currency), entry.Amount.ToString("0.00", CultureInfo.InvariantCulture)),
            new XElement(ns + "CdtDbtInd", entry.Indicator),
            new XElement(ns + "BookgDt", new XElement(ns + "Dt", "2026-03-10")),
            new XElement(ns + "AcctSvcrRef", entry.Reference),
            new XElement(
                ns + "NtryDtls",
                new XElement(
                    ns + "TxDtls",
                    new XElement(ns + "RltdPties", new XElement(ns + "Dbtr", new XElement(ns + "Nm", "Acme Customer"))),
                    new XElement(ns + "RmtInf", new XElement(ns + "Ustrd", entry.Remittance)))));

    private static async Task<JsonElement> ImportCoreAsync(HttpClient client, string xml)
    {
        using var response = await client.UploadImportAsync(xml);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
