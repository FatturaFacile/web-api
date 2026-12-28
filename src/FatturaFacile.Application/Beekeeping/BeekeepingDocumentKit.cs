// <copyright file="BeekeepingDocumentKit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// What every beekeeping document shares: the translated captions of the request locale, the company lines and the table rendering.
/// </summary>
/// <param name="translator">The translator.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="renderer">The table renderer.</param>
/// <param name="clock">The clock.</param>
public sealed class BeekeepingDocumentKit(
    ITranslator translator,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ITabularPdfRenderer renderer,
    IDateTimeProvider clock)
{
    private const string CompanyGroup = "company";

    /// <summary>Formats a date as printed on the documents.</summary>
    /// <param name="day">The date.</param>
    /// <returns>The text "dd/MM/yyyy".</returns>
    public static string Date(DateOnly day) => day.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    /// <summary>Translates a caption of the documents.</summary>
    /// <param name="key">The key under "beekeeping.documents".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text, or the key when it has no translation.</returns>
    public async Task<string> TextAsync(string key, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("beekeeping.documents." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key;

    /// <summary>Translates the captions of a table.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="keys">The keys under "beekeeping.documents".</param>
    /// <returns>The texts, in the order of the keys.</returns>
    public Task<IReadOnlyList<string>> TextsAsync(CancellationToken cancellationToken, params string[] keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        return TranslateAllAsync(keys, cancellationToken);
    }

    /// <summary>Reads the company printed on the documents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The legal name and the address with the VAT number or UID; empty texts when unknown.</returns>
    public async Task<(string Name, string Address)> CompanyAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (tenant is null)
        {
            return (string.Empty, string.Empty);
        }

        var company = tenant.Preferences().TryGetValue(CompanyGroup, out var values) && values.ValueKind == JsonValueKind.Object ? values : (JsonElement?)null;
        string? Option(string key) => company is { } element && element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        string?[] parts = [Option("street") ?? Option("address_line_1"), Option("house_number"), Option("postal_code"), Option("city"), tenant.VatNumber ?? tenant.UidNumber];
        var name = string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName;
        return (name, string.Join(' ', parts.Where(p => !string.IsNullOrWhiteSpace(p))));
    }

    /// <summary>Builds the line with the company and the generation time.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line.</returns>
    public async Task<string> SubtitleAsync(CancellationToken cancellationToken)
    {
        var (name, _) = await CompanyAsync(cancellationToken).ConfigureAwait(false);
        var generated = await TextAsync("generated_at", cancellationToken).ConfigureAwait(false);
        return string.Create(CultureInfo.InvariantCulture, $"{name} - {generated} {clock.UtcNow:dd/MM/yyyy HH:mm}");
    }

    /// <summary>Renders a table document.</summary>
    /// <param name="title">The title.</param>
    /// <param name="headers">The column headers.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="footer">The lines under the table.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    public async Task<BeekeepingFile> TableAsync(
        string title,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows,
        IReadOnlyList<string> footer,
        string fileName,
        CancellationToken cancellationToken)
    {
        var subtitle = await SubtitleAsync(cancellationToken).ConfigureAwait(false);
        var document = new TabularPdfDocument(title, subtitle, headers, rows, footer);
        var content = await renderer.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        return new BeekeepingFile(content, BeekeepingFile.Pdf, fileName);
    }

    private async Task<IReadOnlyList<string>> TranslateAllAsync(string[] keys, CancellationToken cancellationToken)
    {
        var texts = new List<string>(keys.Length);
        foreach (var key in keys)
        {
            texts.Add(await TextAsync(key, cancellationToken).ConfigureAwait(false));
        }

        return texts;
    }
}
