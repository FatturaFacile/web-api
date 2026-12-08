// <copyright file="SdiInvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SdiInvoicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Preflight_ChecksTheFileWithoutSavingIt()
    {
        var (_, client, id) = await ArrangeAsync("SdiPreflight");
        using var owner = client;

        using var response = await owner.PostAsJsonAsync($"{SdiTestSupport.SdiRoot}/invoices/{id}/preflight", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var transmissions = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("<ProgressivoInvio>00000</ProgressivoInvio>", data.GetProperty("xml").GetString(), StringComparison.Ordinal);
        Assert.Equal(0, (await transmissions.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task GenerateXml_StoresTheFile_ThatCanBeDownloadedAndPreviewed()
    {
        var (_, client, id) = await ArrangeAsync("SdiGenerate");
        using var owner = client;
        var root = $"{SdiTestSupport.SdiRoot}/invoices/{id}";

        using var generated = await owner.PostIdempotentAsync(root + "/generate-xml", new { }, "sdi-generate-" + id);
        using var replayed = await owner.PostIdempotentAsync(root + "/generate-xml", new { }, "sdi-generate-" + id);
        var data = (await generated.ReadJsonAsync()).GetProperty("data");
        var fileName = data.GetProperty("file_name").GetString();
        using var download = await owner.GetAtAsync(root + "/download-xml");
        using var preview = await owner.GetAtAsync(root + "/preview-html");
        using var transmissions = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions?search=INV&per_page=5");

        Assert.Equal(HttpStatusCode.OK, generated.StatusCode);
        Assert.True(data.GetProperty("valid").GetBoolean());
        Assert.Equal("FPR12", data.GetProperty("transmission_format").GetString());
        Assert.EndsWith("_00001.xml", fileName, StringComparison.Ordinal);
        Assert.Equal(fileName, (await replayed.ReadJsonAsync()).GetProperty("data").GetProperty("file_name").GetString());
        Assert.Equal("application/xml", download.Content.Headers.ContentType!.MediaType);
        Assert.Equal(fileName, download.Content.Headers.ContentDisposition!.FileName);
        Assert.Contains("<p:FatturaElettronica", await download.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("text/html", preview.Content.Headers.ContentType!.MediaType);
        Assert.Equal("default-src 'none'; style-src 'unsafe-inline'; sandbox", Assert.Single(preview.Headers.GetValues("Content-Security-Policy")));
        var listed = await transmissions.ReadJsonAsync();
        Assert.Equal(1, listed.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(fileName, Assert.Single(listed.GetProperty("data").EnumerateArray()).GetProperty("file_name").GetString());
    }

    [Fact]
    public async Task Operations_AnswerNotFoundOutsideTheTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("SdiIncomplete");
        var customer = await factory.SeedSdiWorldAsync("SdiIncompleteCustomer");
        using var owner = await factory.CreateBearerClientAsync(customer.OwnerEmail);
        var invoice = await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(customer.Customer));
        using var stranger = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var foreign = await stranger.PostAsJsonAsync($"{SdiTestSupport.SdiRoot}/invoices/{invoice.Id()}/preflight", new { });
        using var unknown = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/invoices/{Guid.CreateVersion7()}/download-xml");

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Preflight_NamesTheMissingMasterData()
    {
        var world = await factory.SeedSdiWorldAsync("SdiMasterData");
        var contact = await factory.InGlobalScopeAsync(async ctx =>
        {
            var bare = new Contact(ContactTypes.Customer, "IT");
            bare.SetLegalProfile(LegalTypes.Company, "No Address", null, null);
            bare.AssignTenant(world.Tenant);
            ctx.Contacts.Add(bare);
            await ctx.SaveChangesAsync();
            return bare.Id;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(contact));

        using var response = await owner.PostAsJsonAsync($"{SdiTestSupport.SdiRoot}/invoices/{invoice.Id()}/generate-xml", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("invoice"));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var generate = await client.PostAsJsonAsync($"{SdiTestSupport.SdiRoot}/invoices/{Guid.CreateVersion7()}/generate-xml", new { });
        using var resubmit = await client.PostAsJsonAsync($"{SdiTestSupport.EnvelopesRoot}/{Guid.CreateVersion7()}/resubmit", new { });
        using var test = await client.PostAsJsonAsync(SdiTestSupport.PecTestPath, new { });

        Assert.Equal(419, (int)generate.StatusCode);
        Assert.Equal(419, (int)resubmit.StatusCode);
        Assert.Equal(419, (int)test.StatusCode);
    }

    [Fact]
    public async Task Transmissions_ValidateTheirFilters()
    {
        var (_, client, _) = await ArrangeAsync("SdiFilters");
        using var owner = client;

        using var type = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions?per_page=x");
        using var status = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions?status=zzz");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, type.StatusCode);
        Assert.True((await type.ReadJsonAsync()).HasError("per_page"));
        Assert.True((await status.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task SdiOperations_RequireAuthenticationAndTheModule()
    {
        var (world, client, id) = await ArrangeAsync("SdiAccess");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions");
        using var forbidden = await denied.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions");
        using var readOnly = await reader.PostAsJsonAsync($"{SdiTestSupport.SdiRoot}/invoices/{id}/generate-xml", new { });
        using var read = await reader.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }

    private async Task<(SdiWorld World, HttpClient Client, string InvoiceId)> ArrangeAsync(string label)
    {
        var world = await factory.SeedSdiWorldAsync(label, SdiChannels.Manual);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));
        return (world, client, invoice.Id());
    }
}
