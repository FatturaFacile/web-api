// <copyright file="PlatformImportTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>
/// Imports a CSV of contacts or products: every row is validated, valid rows are saved in chunks and rejected rows go to an
/// error report. Re-running is safe: an existing VAT number or SKU is rejected.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="files">The file store.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="options">The settings.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected collaborators.")]
public sealed class PlatformImportTask(
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<BackgroundTask> tasks,
    IDataExportFileStore files,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork,
    ITenantProvider tenants,
    IOptions<PlatformScaleOptions> options)
{
    private const int Chunk = 200;

    private static readonly ImportedContactValidator ContactRules = new();

    /// <summary>Counts the data rows of a file.</summary>
    /// <param name="content">The file.</param>
    /// <param name="max">The ceiling; counting stops just above it.</param>
    /// <returns>The data rows.</returns>
    /// <exception cref="RequestValidationException">The file is unreadable or empty.</exception>
    public static int CountRows(ReadOnlyMemory<byte> content, int max) => Read(content, max).Count - 1;

    /// <summary>Runs the import.</summary>
    /// <param name="task">The tracked task; the caller saves it.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>False when the task was cancelled; rows already saved stay.</returns>
    /// <exception cref="Exceptions.GoneException">The uploaded file is gone.</exception>
    public Task<bool> RunAsync(BackgroundTask task, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        return RunCoreAsync(task, cancellationToken);
    }

    private static IReadOnlyList<BudgetSheetRow> Read(ReadOnlyMemory<byte> content, int max)
    {
        IReadOnlyList<BudgetSheetRow> rows;
        try
        {
            rows = BudgetCsvReader.Read(content.Span, max + 2);
        }
        catch (InvalidDataException)
        {
            throw RequestValidationException.ForField("file", "The file cannot be read.");
        }

        return rows.Count > 0 ? rows : throw RequestValidationException.ForField("file", "The file is empty.");
    }

    private static bool Money(IReadOnlyDictionary<string, string> values, string key, decimal max, out decimal? number)
    {
        number = null;
        if (!values.TryGetValue(key, out var text))
        {
            return true;
        }

        if (!decimal.TryParse(text, NumberStyles.Number & ~NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsed) || parsed < 0 || parsed > max)
        {
            return false;
        }

        number = parsed;
        return true;
    }

    private async Task<bool> RunCoreAsync(BackgroundTask task, CancellationToken cancellationToken)
    {
        var target = JsonSerializer.Deserialize<ImportParameters>(task.Parameters)!.Target;
        var content = await files.ReadAsync(task.InputPath!, cancellationToken).ConfigureAwait(false) ?? throw PlatformScaleErrors.ArtifactGone();
        var rows = Read(content, task.TotalRows ?? 0);
        var headers = rows[0].Cells.Select(c => c.Trim().ToLowerInvariant()).ToList();
        var seen = await KnownKeysAsync(target, cancellationToken).ConfigureAwait(false);
        var errors = new List<IReadOnlyList<object?>>();
        var processed = 0;
        var imported = 0;
        var failed = 0;
        var cancelled = false;
        foreach (var row in rows.Skip(1))
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 0; i < headers.Count && i < row.Cells.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(row.Cells[i]))
                {
                    values[headers[i]] = row.Cells[i].Trim();
                }
            }

            var reason = string.Equals(target, "products", StringComparison.Ordinal)
                ? await AddProductAsync(values, seen, cancellationToken).ConfigureAwait(false)
                : await AddContactAsync(values, seen, cancellationToken).ConfigureAwait(false);
            processed++;
            if (reason is null)
            {
                imported++;
            }
            else if (++failed <= options.Value.MaxErrorRows)
            {
                errors.Add([row.Number, reason]);
            }

            if (processed % Chunk == 0)
            {
                task.ProcessedRows = processed;
                task.FailedRows = failed;
                task.Progress = Math.Min(99, processed * 100 / Math.Max(1, rows.Count - 1));
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                var id = task.Id;
                if (await executor.CountAsync(tasks.Query().Where(t => t.Id == id && t.CancelRequestedAt != null), cancellationToken).ConfigureAwait(false) > 0)
                {
                    cancelled = true;
                    break;
                }
            }
        }

        task.ProcessedRows = processed;
        task.FailedRows = failed;
        task.Result = JsonSerializer.Serialize(new Dictionary<string, int>(StringComparer.Ordinal) { ["processed"] = processed, ["imported"] = imported, ["rejected"] = failed });
        if (failed > 0)
        {
            task.ErrorReportPath = $"platform-tasks/{tenants.TenantId:N}/{task.Id:N}/errors.csv";
            await files.SaveAsync(task.ErrorReportPath, DataExportCsv.Write(["line", "error"], errors), cancellationToken).ConfigureAwait(false);
        }

        await files.DeleteAsync(task.InputPath!, cancellationToken).ConfigureAwait(false);
        task.InputPath = null;
        return !cancelled;
    }

    private async Task<HashSet<string>> KnownKeysAsync(string target, CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId;
        var query = string.Equals(target, "products", StringComparison.Ordinal)
            ? products.Query().Where(p => p.TenantId == tenant).Select(p => (string?)p.Sku)
            : contacts.Query().Select(c => c.VatNumber);
        var keys = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return keys.Where(k => !string.IsNullOrWhiteSpace(k)).Select(k => k!.ToUpperInvariant()).ToHashSet(StringComparer.Ordinal);
    }

    private async Task<string?> AddContactAsync(IReadOnlyDictionary<string, string> values, HashSet<string> seen, CancellationToken cancellationToken)
    {
        string? Value(string field) => values.GetValueOrDefault(field);
        var row = new ImportedContact(
            Value("type")?.ToLowerInvariant() ?? ContactTypes.Customer,
            Value("country")?.ToUpperInvariant() ?? "IT",
            Value("company_name"),
            Value("first_name"),
            Value("last_name"),
            Value("email"),
            Value("phone"),
            Value("vat_number"),
            Value("fiscal_code"),
            Value("pec"),
            Value("sdi_code"));
        var check = await ContactRules.ValidateAsync(row, cancellationToken).ConfigureAwait(false);
        if (!check.IsValid)
        {
            return string.Join("; ", check.Errors.Select(e => e.ErrorMessage).Distinct(StringComparer.Ordinal));
        }

        var vat = Contact.NormalizeIdentifier(row.VatNumber);
        if (!string.IsNullOrEmpty(vat) && !seen.Add(vat.ToUpperInvariant()))
        {
            return "A contact with this VAT number already exists.";
        }

        var contact = ImportedContactFactory.Create(row);
        contact.AssignTenant(tenants.TenantId);
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        return null;
    }

    private async Task<string?> AddProductAsync(IReadOnlyDictionary<string, string> values, HashSet<string> seen, CancellationToken cancellationToken)
    {
        if (!values.TryGetValue("sku", out var sku) || !values.TryGetValue("name", out var name))
        {
            return "The sku and the name are required.";
        }

        var barcode = values.GetValueOrDefault("barcode");
        var unit = values.GetValueOrDefault("unit_measure") ?? CatalogProduct.DefaultUnitMeasure;
        if (sku.Length > CatalogProduct.SkuMaxLength || name.Length > CatalogProduct.NameMaxLength
            || barcode?.Length > CatalogProduct.BarcodeMaxLength || unit.Length > CatalogProduct.UnitMeasureMaxLength)
        {
            return "A value is too long.";
        }

        if (!Money(values, "cost_price", 999_999_999m, out var cost) || !Money(values, "sale_price", 999_999_999m, out var sale) || !Money(values, "tax_rate", 100m, out var tax))
        {
            return "The prices and the tax rate must be positive numbers with a dot as decimal separator (tax rate up to 100).";
        }

        if (!seen.Add(sku.ToUpperInvariant()))
        {
            return "A product with this SKU already exists.";
        }

        var product = new CatalogProduct(sku, name);
        product.AssignTenant(tenants.TenantId);
        product.SetBarcode(barcode);
        product.Describe(values.GetValueOrDefault("description"), unit);
        product.SetPricing(cost ?? 0m, sale ?? 0m, tax ?? product.TaxRate);
        await products.AddAsync(product, cancellationToken).ConfigureAwait(false);
        return null;
    }
}
