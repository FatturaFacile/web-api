// <copyright file="PrintDesignerSystemTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.PrintDesignerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The eight system templates seeded with the database: each one is listed, valid and renders.</summary>
/// <param name="factory">The API host.</param>
public sealed class PrintDesignerSystemTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task TheSystemTemplates_AreListed_AndEveryOneRenders()
    {
        var world = await factory.SeedPrintWorldAsync("PrintSystem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var system = await SystemTemplatesAsync();
        Assert.Equal(PrintSystemTemplateCatalog.All.Count, system.Count);

        using var list = await client.GetAtAsync($"{Root}?per_page=100");
        var listed = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(row => row.GetProperty("is_system").GetBoolean()).Select(row => row.Id()).ToList();
        Assert.All(system, row => Assert.Contains(row.Id.ToString(), listed, StringComparer.OrdinalIgnoreCase));

        foreach (var (id, _, documentType) in system)
        {
            var format = string.Equals(documentType, PrintDocumentTypes.ZplLabel, StringComparison.Ordinal) ? "zpl" : "pdf";
            using var response = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { format });
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(string.IsNullOrEmpty(data.GetProperty("content").GetString()));
        }
    }

    [Fact]
    public async Task TheSwissInvoice_DrawsThePaymentPart()
    {
        var world = await factory.SeedPrintWorldAsync("PrintSwissQr");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await SystemTemplatesAsync()).Single(t => string.Equals(t.Key, PrintSystemTemplateCatalog.InvoiceSwissQr, StringComparison.Ordinal)).Id;

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { language = "en" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var pdf = Encoding.Latin1.GetString(Convert.FromBase64String(data.GetProperty("content").GetString()!));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Payment part", pdf, StringComparison.Ordinal);
        Assert.Contains("Acceptance point", pdf, StringComparison.Ordinal);
        Assert.False(data.GetProperty("xml_embedded").GetBoolean());
    }

    [Fact]
    public async Task TheSystemTemplates_ValidateWithoutViolations()
    {
        var world = await factory.SeedPrintWorldAsync("PrintSystemValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var definition in PrintSystemTemplateCatalog.All)
        {
            using var response = await client.PostAsJsonAsync(
                $"{Root}/validate",
                TemplateBody(definition.Key, definition.DocumentType, definition.LayoutSchemaJson));
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Empty(data.GetProperty("violations").EnumerateArray());
        }
    }

    [Fact]
    public async Task TheSeeder_IsIdempotent()
    {
        _ = await factory.SeedPrintWorldAsync("PrintSeederTwice");
        var keys = PrintSystemTemplateCatalog.All.Select(d => d.Key).ToList();

        var counts = await factory.InGlobalScopeAsync(async ctx =>
        {
            var seeder = new PrintSystemTemplateSeeder(ctx);
            await seeder.SeedAsync(CancellationToken.None);
            await seeder.SeedAsync(CancellationToken.None);
            var templates = await ctx.Set<PrintDocumentTemplate>().IgnoreQueryFilters().Where(t => t.SystemKey != null && keys.Contains(t.SystemKey)).CountAsync();
            var versions = await ctx.Set<PrintDocumentTemplateVersion>().IgnoreQueryFilters().CountAsync(v => ctx.Set<PrintDocumentTemplate>().IgnoreQueryFilters().Any(t => t.Id == v.TemplateId && t.SystemKey != null && keys.Contains(t.SystemKey)));
            return (templates, versions);
        });

        Assert.Equal(keys.Count, counts.templates);
        Assert.Equal(keys.Count, counts.versions);
    }

    private Task<List<(Guid Id, string Key, string DocumentType)>> SystemTemplatesAsync()
    {
        var keys = PrintSystemTemplateCatalog.All.Select(d => d.Key).ToList();
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<PrintDocumentTemplate>().IgnoreQueryFilters().Where(t => t.SystemKey != null && keys.Contains(t.SystemKey)).Select(t => new { t.Id, t.SystemKey, t.DocumentType }).ToListAsync();
            return rows.ConvertAll(t => (t.Id, t.SystemKey!, t.DocumentType));
        });
    }
}
