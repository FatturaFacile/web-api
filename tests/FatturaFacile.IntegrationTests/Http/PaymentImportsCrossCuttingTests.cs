// <copyright file="PaymentImportsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PaymentImportsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PaymentImportsTestSupport.Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var upload = await client.UploadImportAsync("<x/>");
        using var match = await client.PostAsJsonAsync($"{Root}/{id}/lines/{id}/match", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, index.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, upload.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, match.StatusCode);
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsDenied");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var import = await owner.ImportAsync(CamtEntry.Credit(10m, "x"));
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{import.Id()}");
        using var upload = await client.UploadImportAsync(PaymentImportsTestSupport.BuildCamt(CamtEntry.Credit(1m, "x")));
        using var match = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{import.FirstLineId("unmatched")}/match", new { invoice_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, upload.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, match.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var import = await owner.ImportAsync(CamtEntry.Credit(10m, "x"));
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync($"{Root}/{import.Id()}");
        using var upload = await client.UploadImportAsync(PaymentImportsTestSupport.BuildCamt(CamtEntry.Credit(1m, "x")));
        using var match = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{import.FirstLineId("unmatched")}/match", new { invoice_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, upload.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, match.StatusCode);
    }

    [Fact]
    public async Task ImportsOfAnotherTenant_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsTenant");
        var other = await factory.SeedCatalogWorldAsync("ImportsTenantOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await owner.CreateInvoiceAsync(contact);
        var import = await owner.ImportAsync(CamtEntry.Credit(10m, "x"));
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var show = await intruder.GetAtAsync($"{Root}/{import.Id()}");
        using var list = await intruder.GetAtAsync(Root);
        using var match = await intruder.PostAtAsync($"{Root}/{import.Id()}/lines/{import.FirstLineId("unmatched")}/match", new { invoice_id = invoice.Id() });
        var untouched = await owner.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, match.StatusCode);
        Assert.Equal("unpaid", untouched.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var upload = await client.UploadImportAsync(PaymentImportsTestSupport.BuildCamt(CamtEntry.Credit(1m, "x")));
        using var match = await client.PostAtAsync($"{Root}/{id}/lines/{id}/match", new { });

        Assert.Equal(419, (int)upload.StatusCode);
        Assert.Equal(419, (int)match.StatusCode);
    }

    [Fact]
    public async Task Upload_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "import-" + Guid.NewGuid().ToString("N");
        var xml = PaymentImportsTestSupport.BuildCamt(CamtEntry.Credit(10m, "x"));

        using var first = await client.UploadIdempotentAsync(xml, key);
        using var replay = await client.UploadIdempotentAsync(xml, key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }
}
