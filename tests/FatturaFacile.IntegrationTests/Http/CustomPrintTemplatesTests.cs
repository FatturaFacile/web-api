// <copyright file="CustomPrintTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Print templates and the template and PDF of documents over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomPrintTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/custom-fields/print-templates";
    private const string Documents = "/api/v1/custom-fields/documents";

    /// <summary>Templates are listed, saved, copied, made default and deleted; system ones are read only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("CpLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var system = (await DataAsync(await client.GetAtAsync($"{Root}?document_type=invoice"))).EnumerateArray().ToList();
        var standard = system.Single(t => string.Equals(t.GetProperty("code").GetString(), "standard-clean-invoice", StringComparison.Ordinal));
        var first = await DataAsync(await client.PostAsJsonAsync(Root, Body("invoice", "My Invoice", isDefault: true)));
        var second = await DataAsync(await client.PostAsJsonAsync(Root, Body("invoice", "My Invoice", isDefault: true)));
        var updated = await DataAsync(await client.PutJsonAsync($"{Root}/{first.Id()}", new { name = "Renamed", brand = "Acme" }));
        var demoted = await DataAsync(await client.GetAtAsync($"{Root}/{first.Id()}"));
        var copy = await DataAsync(await client.PostAsJsonAsync($"{Root}/{standard.Id()}/duplicate", new { }));
        var promoted = await DataAsync(await client.PostAsJsonAsync($"{Root}/{standard.Id()}/default", new { }));
        var claimed = await DataAsync(await client.PostAsJsonAsync($"{Root}/{second.Id()}/default", new { }));
        var stored = await DataAsync(await client.GetAtAsync($"{Root}/{second.Id()}"));
        using var readOnly = await client.PutJsonAsync($"{Root}/{standard.Id()}", new { name = "x" });
        using var kept = await client.DeleteAtAsync($"{Root}/{standard.Id()}");
        using var deleted = await client.DeleteAtAsync($"{Root}/{first.Id()}");
        using var gone = await client.GetAtAsync($"{Root}/{first.Id()}");
        var third = await DataAsync(await client.PostAsJsonAsync(Root, Body("invoice", "My Invoice")));

        Assert.True(standard.GetProperty("is_system").GetBoolean());
        Assert.Equal(JsonValueKind.Null, standard.GetProperty("blocks").ValueKind);
        Assert.Equal("my-invoice", first.GetProperty("code").GetString());
        Assert.Equal("my-invoice-2", second.GetProperty("code").GetString());
        Assert.Equal(2, updated.GetProperty("version").GetInt32());
        Assert.False(demoted.GetProperty("is_default").GetBoolean());
        Assert.False(copy.GetProperty("is_system").GetBoolean());
        Assert.False(copy.GetProperty("is_default").GetBoolean());
        Assert.True(promoted.GetProperty("is_default").GetBoolean());
        Assert.NotEqual(standard.Id(), promoted.Id());
        Assert.True((await readOnly.ReadJsonAsync()).HasError("template"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kept.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(second.Id(), claimed.Id());
        Assert.True(stored.GetProperty("is_default").GetBoolean());
        Assert.Equal("my-invoice-3", third.GetProperty("code").GetString());
    }

    /// <summary>Invalid payloads are refused, other companies see nothing and readers cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_ValidationAndAccess()
    {
        var world = await factory.SeedCatalogWorldAsync("CpAccess");
        var other = await factory.SeedCatalogWorldAsync("CpOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "CpDenied", TenantRoles.Member, "deny:custom_fields");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        var mine = await DataAsync(await client.PostAsJsonAsync(Root, Body("quote", "Mine")));

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var blocked = await client.PostAsJsonAsync(Root, new { document_type = "quote", name = "x", blocks = new[] { new { id = "q", type = "swiss_qr_bill" } } });
        using var hidden = await foreign.GetAtAsync($"{Root}/{mine.Id()}");
        using var hijack = await foreign.PutJsonAsync($"{Root}/{mine.Id()}", new { name = "stolen" });
        using var write = await reader.PostAsJsonAsync(Root, Body("quote", "No"));
        using var read = await denied.GetAtAsync(Root);

        var errors = await empty.ReadJsonAsync();
        Assert.All(new[] { "document_type", "name", "blocks" }, key => Assert.True(errors.HasError(key), key));
        Assert.True((await blocked.ReadJsonAsync()).HasError("blocks.0.type"));
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("custom_print_template_not_found", (await hidden.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hijack.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, read.StatusCode);
    }

    /// <summary>An exported template imports with each strategy; broken envelopes are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_ExportImport()
    {
        var world = await factory.SeedCatalogWorldAsync("CpPort");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var mine = await DataAsync(await client.PostAsJsonAsync(Root, new
        {
            document_type = "invoice",
            name = "Portable",
            blocks = new[] { new { id = "t", type = "rich_text", props = new { html = "{{ custom.po }}" } } },
        }));

        var envelope = await DataAsync(await client.GetAtAsync($"{Root}/{mine.Id()}/export"));
        using var download = await client.GetAtAsync($"{Root}/{mine.Id()}/export?download=1");
        var skipped = await DataAsync(await client.PostAsJsonAsync($"{Root}/import", new { envelope, strategy = "skip" }));
        var replaced = await DataAsync(await client.PostAsJsonAsync($"{Root}/import", new { envelope, strategy = "replace" }));
        using var renamed = await client.PostAsJsonAsync($"{Root}/import", new { envelope });
        using var format = await client.PostAsJsonAsync($"{Root}/import", new { envelope = new { format = "x" } });
        using var version = await client.PostAsJsonAsync($"{Root}/import", new { envelope = new { format = "fatturafacile.print-template", schema_version = 9 } });
        using var invalid = await client.PostAsJsonAsync($"{Root}/import", new { envelope = new { format = "fatturafacile.print-template", schema_version = 1, template = new { name = "x" } } });
        using var missing = await client.PostAsJsonAsync($"{Root}/import", new { strategy = "merge" });

        Assert.Equal("fatturafacile.print-template", envelope.GetProperty("format").GetString());
        Assert.Equal("print-template-portable.json", download.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal("skipped", skipped.GetProperty("status").GetString());
        Assert.Equal("po", skipped.GetProperty("warnings")[0].GetProperty("key").GetString());
        Assert.Equal("replaced", replaced.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Created, renamed.StatusCode);
        Assert.Equal("portable-2", (await renamed.ReadJsonAsync()).GetProperty("data").GetProperty("template").GetProperty("code").GetString());
        foreach (var response in new[] { format, version, invalid })
        {
            Assert.True((await response.ReadJsonAsync()).HasError("envelope"));
        }

        var errors = await missing.ReadJsonAsync();
        Assert.All(new[] { "envelope", "strategy" }, key => Assert.True(errors.HasError(key), key));
    }

    /// <summary>Previews and document PDFs render; templates are assigned and cleared.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_PreviewPdfAndAssign()
    {
        var world = await factory.SeedCatalogWorldAsync("CpDoc");
        var other = await factory.SeedCatalogWorldAsync("CpDocOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme Print");
        var (invoice, quote, note) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var draft = new Invoice(contact, "CP-I1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            draft.AssignTenant(world.Tenant);
            var offer = new Quote(contact, "CP-Q1", new DateOnly(2026, 3, 1), "CHF");
            offer.AssignTenant(world.Tenant);
            var delivery = new DeliveryNote(contact, "CP-D1", new DateOnly(2026, 3, 1));
            delivery.AssignTenant(world.Tenant);
            ctx.AddRange(draft, offer, delivery);
            await ctx.SaveChangesAsync();
            return (draft.Id, offer.Id, delivery.Id);
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await DataAsync(await client.PostAsJsonAsync(Root, Body("quote", "Offer")));
        var template = new { blocks = new[] { new { id = "t", type = "rich_text", props = new { html = "<b>{{ document.number }}</b><script>x</script>" } } } };

        using var sample = await client.PostAsJsonAsync($"{Root}/preview", new { document_type = "invoice", template });
        using var page = await client.PostAsJsonAsync($"{Root}/preview", new { document_type = "quote", template, document_id = quote, format = "html" });
        using var saved = await client.PostAsJsonAsync($"{Root}/preview", new { document_type = "quote", template_id = mine.Id(), locale = "de" });
        using var nothing = await client.PostAsJsonAsync($"{Root}/preview", new { document_type = "quote" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/preview", new { document_type = "quote", template_id = Guid.NewGuid() });

        foreach (var (type, id) in new[] { ("invoice", invoice), ("quote", quote), ("delivery_note", note) })
        {
            using var pdf = await client.GetAtAsync($"{Documents}/{type}/{id}/pdf");
            Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
            Assert.StartsWith("%PDF-", await pdf.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        }

        var assigned = await DataAsync(await client.PutJsonAsync($"{Documents}/quote/{quote}/template", new { print_template_id = mine.Id() }));
        using var chosen = await client.GetAtAsync($"{Documents}/quote/{quote}/pdf?template_id={mine.Id()}&locale=fr");
        var cleared = await DataAsync(await client.PutJsonAsync($"{Documents}/quote/{quote}/template", new { print_template_id = (string?)null }));
        using var absent = await client.PutJsonAsync($"{Documents}/quote/{quote}/template", new { });
        using var wrongType = await client.PutJsonAsync($"{Documents}/invoice/{invoice}/template", new { print_template_id = mine.Id() });
        using var wrongPdf = await client.GetAtAsync($"{Documents}/invoice/{invoice}/pdf?template_id={mine.Id()}");
        using var stolen = await foreign.GetAtAsync($"{Documents}/quote/{quote}/pdf");
        using var missing = await client.GetAtAsync($"{Documents}/order/{quote}/pdf");

        Assert.Equal("application/pdf", sample.Content.Headers.ContentType?.MediaType);
        Assert.Equal("text/html", page.Content.Headers.ContentType?.MediaType);
        var html = await page.Content.ReadAsStringAsync();
        Assert.Contains("<b>CP-Q1</b>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", html, StringComparison.Ordinal);
        Assert.Contains("sandbox", string.Join(';', page.Headers.GetValues("Content-Security-Policy")), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.True((await nothing.ReadJsonAsync()).HasError("template"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(mine.Id(), assigned.GetProperty("print_template_id").GetString());
        Assert.Equal(HttpStatusCode.OK, chosen.StatusCode);
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("print_template_id").ValueKind);
        Assert.True((await absent.ReadJsonAsync()).HasError("print_template_id"));
        Assert.All(new[] { wrongType, wrongPdf, stolen, missing }, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
    }

    private static object Body(string type, string name, bool isDefault = false) => new
    {
        document_type = type,
        name,
        is_default = isDefault,
        blocks = new[] { new { id = "header", type = "company_header" } },
    };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, body.GetRawText());
        return body.GetProperty("data");
    }
}
