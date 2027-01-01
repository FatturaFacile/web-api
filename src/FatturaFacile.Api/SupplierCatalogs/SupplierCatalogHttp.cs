// <copyright file="SupplierCatalogHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.SupplierCatalogs;

namespace FatturaFacile.Api.SupplierCatalogs;

/// <summary>Reading of the requests of the supplier catalog.</summary>
public static class SupplierCatalogHttp
{
    /// <summary>The module code.</summary>
    public const string Module = "supplier_catalog";

    /// <summary>The route of the module.</summary>
    public const string Route = "api/v{version:apiVersion}/supplier-catalog";

    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Runs the read filter operation.</summary>
    /// <param name="query">The query.</param>
    /// <returns>The result of the read filter operation.</returns>
    public static CatalogItemFilter ReadFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        string? Text(string name) => query.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value) ? value.ToString() : null;
        decimal? Number(string name) => decimal.TryParse(Text(name), NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null;
        var suppliers = query["supplier_id"].Concat(query["supplier_id[]"])
            .Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty)
            .Where(id => id != Guid.Empty)
            .ToList();
        return new CatalogItemFilter(
            Text("q"),
            Text("ean_gtin"),
            Text("manufacturer_code"),
            suppliers,
            Text("etim_class"),
            Text("merchandise_group"),
            Text("availability_status"),
            Flag(Text("promoted")),
            Number("price_min"),
            Number("price_max"));
    }

    /// <summary>Reads a boolean of the query string.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The flag, or nothing.</returns>
    public static bool? Flag(string? value) => value?.ToUpperInvariant() switch
    {
        "1" or "TRUE" => true,
        "0" or "FALSE" => false,
        _ => null,
    };

    /// <summary>Runs the read import async operation.</summary>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the read import async operation.</returns>
    public static Task<CatalogImportInput> ReadImportAsync(ImportForm form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return ReadImportCoreAsync(form, cancellationToken);
    }

    /// <summary>Runs the read bytes async operation.</summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the read bytes async operation.</returns>
    public static async Task<byte[]> ReadBytesAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return [];
        }

        var content = new byte[file.Length];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(content, cancellationToken).ConfigureAwait(false);
        }

        return content;
    }

    private static async Task<CatalogImportInput> ReadImportCoreAsync(ImportForm form, CancellationToken cancellationToken)
    {
        var options = ReadJson<CatalogParseOptions>(form.Options, "options") ?? new CatalogParseOptions();
        options.Columns = ReadJson<CatalogParseOptions>(form.Mapping, "mapping")?.Columns ?? options.Columns;
        var content = await ReadBytesAsync(form.File, cancellationToken).ConfigureAwait(false);
        return new CatalogImportInput(form.SupplierId, form.File?.FileName ?? string.Empty, content, form.Format, form.Currency, form.DiffThreshold, options);
    }

    private static T? ReadJson<T>(string? json, string field)
        where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json, Json);
        }
        catch (JsonException)
        {
            throw CatalogErrors.Invalid("json_invalid", field, "The field must be a JSON object.");
        }
    }
}
