// <copyright file="ToolCamtTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable MA0136 // Raw XML literals read better on several lines.

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The account statement viewer over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ToolCamtTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = "/api/v1/tools/camt-statement";

    private const string Document = """
        <Document><BkToCstmrStmt><Stmt><Id>S1</Id><Acct><Id><IBAN>CH9300762011623852957</IBAN></Id><Ccy>CHF</Ccy></Acct>
          <Ntry><Amt Ccy="CHF">12.50</Amt><CdtDbtInd>CRDT</CdtDbtInd><Sts><Cd>BOOK</Cd></Sts><BookgDt><Dt>2026-03-02</Dt></BookgDt><AddtlNtryInf>=cmd;x</AddtlNtryInf></Ntry>
          <Ntry><Amt Ccy="CHF">3.00</Amt><CdtDbtInd>DBIT</CdtDbtInd><Sts><Cd>PDNG</Cd></Sts><BookgDt><Dt>2026-03-03</Dt></BookgDt></Ntry>
        </Stmt></BkToCstmrStmt></Document>
        """;

    /// <summary>Members read statements and export the chosen rows with neutralized formulas.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Statements_AreReadAndExported()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsCamt");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var read = await PostAsync(member, $"{Route}/read", Document);
        using var all = await PostAsync(member, $"{Route}/csv", Document);
        using var one = await PostAsync(member, $"{Route}/csv", Document, "1");

        var view = await read.DataAsync();
        Assert.Equal(2, view.GetProperty("movements").GetArrayLength());
        Assert.Equal("CH9300762011623852957", view.GetProperty("statements")[0].GetProperty("account").GetString());
        Assert.Equal("text/csv", all.Content.Headers.ContentType?.MediaType);
        var csv = await all.Content.ReadAsStringAsync();
        Assert.Contains("'=cmd;x", csv, StringComparison.Ordinal);
        Assert.Contains("12.50", csv, StringComparison.Ordinal);
        Assert.Equal(3, csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Equal(2, (await one.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length);
    }

    /// <summary>Unreadable files, empty requests, bad rows and anonymous callers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BadRequests_AreRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsCamtBad");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient();

        using var unreadable = await PostAsync(member, $"{Route}/read", "<broken");
        using var noFile = await member.PostAsync(new Uri($"{Route}/read", UriKind.Relative), new MultipartFormDataContent { { new StringContent("1"), "rows" } });
        using var noRows = await PostAsync(member, $"{Route}/csv", Document, "99");
        using var badRows = await PostAsync(member, $"{Route}/csv", Document, "a");
        using var unsigned = await PostAsync(anonymous, $"{Route}/read", Document);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreadable.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRows.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRows.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string route, string document, string? rows = null)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(document)), "files", "march.xml");
        if (rows is not null)
        {
            form.Add(new StringContent(rows), "rows");
        }

        return await client.PostAsync(new Uri(route, UriKind.Relative), form);
    }
}
