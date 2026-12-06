// <copyright file="CorrectiveNotesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CorrectiveNotesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Credit = "/api/v1/invoicing/credit-notes";
    private const string Debit = "/api/v1/invoicing/debit-notes";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var credit = await client.PostAsJsonAsync(Credit, new { });
        using var apply = await client.PostAsJsonAsync($"{Credit}/{Guid.CreateVersion7()}/apply", new { });
        using var debit = await client.PostAsJsonAsync(Debit, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, credit.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, apply.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, debit.StatusCode);
    }

    [Fact]
    public async Task DeniedAndReadOnlyUsers_AreForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesDenied");

        foreach (var email in new[] { world.DeniedEmail, world.ReaderEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var credit = await client.PostAsJsonAsync(Credit, new { });
            using var apply = await client.PostAsJsonAsync($"{Credit}/{Guid.CreateVersion7()}/apply", new { });
            using var debit = await client.PostAsJsonAsync(Debit, new { });

            Assert.Equal(HttpStatusCode.Forbidden, credit.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, apply.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, debit.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var credit = await client.PostAsJsonAsync(Credit, new { });
        using var apply = await client.PostAsJsonAsync($"{Credit}/{Guid.CreateVersion7()}/apply", new { });
        using var debit = await client.PostAsJsonAsync(Debit, new { });

        Assert.Equal(419, (int)credit.StatusCode);
        Assert.Equal(419, (int)apply.StatusCode);
        Assert.Equal(419, (int)debit.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("NotesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);
        var key = "note-" + Guid.NewGuid().ToString("N");
        var body = new { original_invoice_id = original.Id(), items = new[] { new { description = "Widget", quantity = 1, unit_price = 10, tax_rate = 22 } } };
        var other = new { original_invoice_id = original.Id(), items = new[] { new { description = "Widget", quantity = 1, unit_price = 20, tax_rate = 22 } } };

        using var first = await client.PostIdempotentAsync(Credit, body, key);
        using var replay = await client.PostIdempotentAsync(Credit, body, key);
        using var different = await client.PostIdempotentAsync(Credit, other, key);
        using var debitFirst = await client.PostIdempotentAsync(Debit, body, key + "-debit");
        using var debitReplay = await client.PostIdempotentAsync(Debit, body, key + "-debit");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal((await debitFirst.ReadJsonAsync()).GetProperty("data").Id(), (await debitReplay.ReadJsonAsync()).GetProperty("data").Id());
    }
}
