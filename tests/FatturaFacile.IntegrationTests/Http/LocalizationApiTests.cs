// <copyright file="LocalizationApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Localization settings, translation editor, record and document languages over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class LocalizationApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/settings/localization";
    private const string Translations = "/api/v1/settings/translations";

    /// <summary>Members read the settings, owners change them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AndProfileLocale()
    {
        var world = await factory.SeedCatalogWorldAsync("L10nSet");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        // A plain member: the read-only role cannot change anything, not even its own language
        using var member = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var body = new { active_locales = new[] { "de-CH", "en" }, default_locale = "de-CH", number_format = new { decimal_separator = ".", thousands_separator = "'" }, date_format = "dd.MM.yyyy" };

        using var forbidden = await member.PutJsonAsync(Settings, body);
        using var saved = await owner.PutJsonAsync(Settings, body);
        using var read = await member.GetAtAsync(Settings);
        using var invalid = await owner.PutJsonAsync(Settings, new { active_locales = new[] { "en" }, default_locale = "de-CH" });
        using var profile = await member.PutJsonAsync("/api/v1/profile/locale", new { locale = "fr-CH" });
        using var unknown = await member.PutJsonAsync("/api/v1/profile/locale", new { locale = "es" });

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("de-CH", (await read.DataAsync()).GetProperty("default_locale").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    /// <summary>Overrides are written, listed, exported, imported and stay inside the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Translations_AreOverriddenPerCompany()
    {
        var world = await factory.SeedCatalogWorldAsync("L10nText");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "l10n-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var path = $"{Translations}/iam/impersonation.started";
        var search = $"{Translations}?filter[locale]=en&filter[search]=iam.impersonation.started";

        using var forbidden = await member.PutJsonAsync(path, new { locale = "en", value = "Nope" });
        using var saved = await owner.PutJsonAsync(path, new { locale = "en", value = "Support session open." });
        using var listed = await member.GetAtAsync(search);
        using var other = await foreign.GetAtAsync(search);
        using var badLocale = await owner.GetAtAsync($"{Translations}?filter[locale]=es");
        using var exported = await owner.GetAtAsync($"{Translations}/export?locales=en&format=csv");
        using var preview = await ImportAsync(owner, "key,en\niam.impersonation.ended,Closed.\nnope.key,X\n", dryRun: true);
        using var rejected = await ImportAsync(owner, "key,en\nnope.key,X\n", dryRun: false);
        using var imported = await ImportAsync(owner, "key,en\niam.impersonation.ended,Closed.\n", dryRun: false);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("tenant", (await listed.DataAsync()).GetProperty("rows")[0].GetProperty("origin").GetString());
        Assert.Equal("system", (await other.DataAsync()).GetProperty("rows")[0].GetProperty("origin").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLocale.StatusCode);
        Assert.Contains("Support session open.", await exported.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(1, (await preview.DataAsync()).GetProperty("rejected").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal(1, (await imported.DataAsync()).GetProperty("created").GetInt32());
    }

    /// <summary>Record and document languages respect roles, module access, state and company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RecordAndDocumentLanguages()
    {
        var world = await factory.SeedCatalogWorldAsync("L10nDoc");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "l10ndoc-foreign", TenantRoles.Owner);
        var contact = await factory.AddContactAsync(world.Tenant, "Lingua SA");
        var (categoryId, invoiceId) = await factory.InGlobalScopeAsync(async context =>
        {
            var category = new ProductCategory("Wine");
            category.AssignTenant(world.Tenant);
            var invoice = new Invoice(contact, "L10N-1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            invoice.AssignTenant(world.Tenant);
            _ = context.Add(category);
            _ = context.Add(invoice);
            _ = await context.SaveChangesAsync();
            return (category.Id, invoice.Id);
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var record = $"/api/v1/product-categories/{categoryId}/translations";
        var document = $"/api/v1/documents/invoice/{invoiceId}/locale";
        var body = new { translations = new Dictionary<string, object>(StringComparer.Ordinal) { ["de-CH"] = new { name = "Wein" } } };

        using var forbidden = await denied.PutJsonAsync(record, body);
        using var saved = await owner.PutJsonAsync(record, body);
        using var badField = await owner.PutJsonAsync(record, new { translations = new Dictionary<string, object>(StringComparer.Ordinal) { ["de-CH"] = new { symbol = "W" } } });
        using var hidden = await foreign.GetAtAsync(record);
        using var noModule = await denied.GetAtAsync(document);
        using var changed = await owner.PutJsonAsync(document, new { locale = "fr-CH" });
        using var read = await owner.GetAtAsync(document);
        using var stranger = await foreign.GetAtAsync(document);
        using var print = await owner.GetAtAsync($"/api/v1/sales/invoices/{invoiceId}/italian-translation-print");
        using var pdf = await owner.GetAtAsync($"/api/v1/documents/invoice/{invoiceId}/pdf");
        using var shown = await owner.GetAtAsync($"/api/v1/documents/invoice/{invoiceId}/pdf?inline=true");
        using var noQuote = await owner.GetAtAsync($"/api/v1/documents/quote/{invoiceId}/pdf");
        using var noNote = await owner.GetAtAsync($"/api/v1/documents/delivery_note/{invoiceId}/pdf");
        using var strangerPdf = await foreign.GetAtAsync($"/api/v1/documents/invoice/{invoiceId}/pdf");
        using var deniedPdf = await denied.GetAtAsync($"/api/v1/documents/invoice/{invoiceId}/pdf");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Contains((await saved.DataAsync()).GetProperty("locales").EnumerateArray(), l => string.Equals(l.GetProperty("values").GetProperty("name").GetString(), "Wein", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badField.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("fr-CH", (await read.DataAsync()).GetProperty("locale").GetString());
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, print.StatusCode);
        Assert.Equal((HttpStatusCode.OK, "application/pdf"), (pdf.StatusCode, pdf.Content.Headers.ContentType?.MediaType));
        Assert.Equal(("attachment", "inline"), (pdf.Content.Headers.ContentDisposition?.DispositionType, shown.Content.Headers.ContentDisposition?.DispositionType));
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (noQuote.StatusCode, noNote.StatusCode));
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.Forbidden), (strangerPdf.StatusCode, deniedPdf.StatusCode));
    }

    private static async Task<HttpResponseMessage> ImportAsync(HttpClient client, string csv, bool dryRun)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent(Encoding.UTF8.GetBytes(csv));
        using var flag = new StringContent(dryRun ? "1" : "0");
        form.Add(file, "file", "sheet.csv");
        form.Add(flag, "dry_run");
        return await client.PostAsync(new Uri(Translations + "/import", UriKind.Relative), form);
    }
}
