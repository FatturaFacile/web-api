// <copyright file="InventorySafetySheetSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers of the shelf-life rule, safety data sheet and serial warranty HTTP tests.
/// </summary>
public static class InventorySafetySheetSupport
{
    /// <summary>
    /// The first bytes of a PDF file, followed by some text.
    /// </summary>
    public static readonly byte[] PdfBytes = [.. "%PDF-1.7\nsafety data sheet"u8];

    /// <summary>
    /// Adds a stock item category.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="name">The name.</param>
    /// <returns>The category identifier.</returns>
    public static Task<Guid> AddItemCategoryAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new StockItemCategory($"CAT-{Guid.NewGuid():N}"[..20], name);
            category.AssignTenant(tenantId);
            _ = ctx.StockItemCategories.Add(category);
            _ = await ctx.SaveChangesAsync();
            return category.Id;
        });
    }

    /// <summary>
    /// Gets how many shelf-life rules exist in the database for a tenant, including deleted ones.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The number of rows.</returns>
    public static Task<int> ShelfLifeRuleRowsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.CustomerShelfLifeRules.IgnoreQueryFilters().CountAsync(r => r.TenantId == tenantId));
    }

    /// <summary>
    /// Uploads a revision of a safety data sheet.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="sheetId">The sheet.</param>
    /// <param name="fields">The form fields (name and value; the name "hazard_classes[]" may repeat).</param>
    /// <param name="file">The PDF file, or <see langword="null"/> to send none.</param>
    /// <param name="fileName">The file name.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> UploadVersionAsync(this HttpClient client, Guid sheetId, IEnumerable<(string Name, string Value)> fields, byte[]? file, string fileName = "sds.pdf")
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(fields);
        return SendVersionAsync(client, sheetId, fields, file, fileName);
    }

    /// <summary>
    /// Creates a safety data sheet and returns its identifier.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="productId">The product.</param>
    /// <param name="language">The language.</param>
    /// <param name="title">The title.</param>
    /// <returns>The sheet identifier.</returns>
    public static Task<Guid> CreateSheetAsync(this HttpClient client, Guid productId, string language, string title)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostSheetAsync(client, productId, language, title);
    }

    private static async Task<HttpResponseMessage> SendVersionAsync(HttpClient client, Guid sheetId, IEnumerable<(string Name, string Value)> fields, byte[]? file, string fileName)
    {
        var path = new Uri($"{InventoryTestSupport.Root}/safety-sheets/{sheetId}/versions", UriKind.Relative);
        using var content = new MultipartFormDataContent();
        foreach (var (name, value) in fields)
        {
            content.Add(new StringContent(value), name);
        }

        if (file is not null)
        {
            content.Add(new ByteArrayContent(file), "file", fileName);
        }

        if (content.Any())
        {
            return await client.PostAsync(path, content);
        }

        // MultipartFormDataContent without parts is not a readable form: a browser sends the closing boundary alone
        using var empty = new ByteArrayContent("--empty--\r\n"u8.ToArray());
        empty.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data; boundary=empty");
        return await client.PostAsync(path, empty);
    }

    private static async Task<Guid> PostSheetAsync(HttpClient client, Guid productId, string language, string title)
    {
        using var response = await client.PostAsJsonAsync(InventoryTestSupport.Root + "/safety-sheets", new { product_id = productId, language, title });
        response.EnsureSuccessStatusCode();
        return Guid.Parse((await response.DataAsync()).GetProperty("id").GetString()!);
    }
}
