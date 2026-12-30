// <copyright file="DossierExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Exports a dossier as structured JSON, CSV, XLSX or PDF, with translated titles and headers.</summary>
/// <param name="translator">The translator.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class DossierExporter(ITranslator translator, ITabularPdfRenderer pdf)
{
    private static readonly JsonSerializerOptions Indented = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Gets the accepted formats.</summary>
    public static IReadOnlyList<string> Formats { get; } = ["pdf", "csv", "xlsx", "json"];

    /// <summary>Exports a dossier.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="format">The format.</param>
    /// <param name="section">The section.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="BusinessRuleViolationException">The format or the section is unknown.</exception>
    public Task<LedgerExportFile> ExportAsync(DossierDto dossier, string format, string section, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return Formats.Contains(format, StringComparer.Ordinal) && DossierTableLayout.Sections.Contains(section, StringComparer.Ordinal)
            ? ExportCoreAsync(dossier, format, section, cancellationToken)
            : throw TransferPricingErrors.InvalidExport();
    }

    private static byte[] Json(DossierDto dossier, string section)
    {
        var data = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["fiscal_year"] = dossier.FiscalYear,
            ["checksum"] = dossier.Checksum,
            ["generated_at"] = dossier.GeneratedAt,
        };
        switch (section)
        {
            case DossierTableLayout.Italy:
                data["it_country_file"] = dossier.ItCountryFile;
                break;
            case DossierTableLayout.Switzerland:
                data["ch_estv_dossier"] = dossier.ChEstvDossier;
                break;
            case DossierTableLayout.Schedule:
                data["invoice_schedule"] = dossier.BenefitTestEvidence.InvoiceSchedule;
                break;
            default:
                data["it_country_file"] = dossier.ItCountryFile;
                data["ch_estv_dossier"] = dossier.ChEstvDossier;
                data["cost_base_reconciliation"] = dossier.CostBaseReconciliation;
                data["benefit_test_evidence"] = dossier.BenefitTestEvidence;
                break;
        }

        return JsonSerializer.SerializeToUtf8Bytes(data, Indented);
    }

    private static byte[] Csv(IReadOnlyList<DossierTable> tables)
    {
        var rows = new List<IReadOnlyList<string>>();
        foreach (var table in tables)
        {
            rows.Add([table.Title]);
            rows.Add(table.Headers);
            rows.AddRange(table.Rows.Select(row => (IReadOnlyList<string>)[.. row.Select(DossierTableLayout.Text)]));
            rows.Add([]);
        }

        return CsvDocument.ToBytes(rows);
    }

    private static byte[] Xlsx(IReadOnlyList<DossierTable> tables)
    {
        var workbook = new XlsxWorkbookWriter();
        foreach (var table in tables)
        {
            _ = workbook.AddSheet(table.Name, table.Headers, table.Rows);
        }

        return workbook.ToArray();
    }

    private async Task<LedgerExportFile> ExportCoreAsync(DossierDto dossier, string format, string section, CancellationToken cancellationToken)
    {
        var name = string.Create(
            CultureInfo.InvariantCulture,
            $"tp-dossier-{dossier.FiscalYear}-{section}-{dossier.Checksum[..8]}.{format}");
        if (string.Equals(format, "json", StringComparison.Ordinal))
        {
            return new LedgerExportFile(Json(dossier, section), "application/json", name);
        }

        var tables = await TablesAsync(dossier, section, cancellationToken).ConfigureAwait(false);
        return format switch
        {
            "csv" => new LedgerExportFile(Csv(tables), "text/csv; charset=UTF-8", name),
            "xlsx" => new LedgerExportFile(Xlsx(tables), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name),
            _ => new LedgerExportFile(await PdfAsync(dossier, tables, cancellationToken).ConfigureAwait(false), "application/pdf", name),
        };
    }

    private async Task<byte[]> PdfAsync(DossierDto dossier, IReadOnlyList<DossierTable> tables, CancellationToken cancellationToken)
    {
        var title = await TextAsync("title", "Benefit test dossier and country file, fiscal year :year", cancellationToken, ("year", dossier.FiscalYear)).ConfigureAwait(false);
        var checksum = await TextAsync("checksum", "SHA-256 checksum", cancellationToken).ConfigureAwait(false);
        var generated = await TextAsync("generated_at", "Generated at", cancellationToken).ConfigureAwait(false);
        var label = await TextAsync("status", "Status", cancellationToken).ConfigureAwait(false);
        var status = await TextAsync("status_" + dossier.Status, dossier.Status, cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { checksum + ": " + dossier.Checksum },
            new[] { generated + ": " + dossier.GeneratedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) },
        };
        foreach (var table in tables)
        {
            rows.Add([string.Empty]);
            rows.Add([table.Title]);
            rows.Add(table.Headers);
            rows.AddRange(table.Rows.Select(row => (IReadOnlyList<string>)[.. row.Select(DossierTableLayout.Text)]));
        }

        var document = new TabularPdfDocument(title, label + ": " + status, [], rows, []);
        return await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<DossierTable>> TablesAsync(DossierDto dossier, string section, CancellationToken cancellationToken)
    {
        var tables = new List<DossierTable>();
        var headers = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, columns, rows) in DossierTableLayout.Of(dossier, section))
        {
            var titles = new List<string>();
            foreach (var column in columns)
            {
                if (!headers.TryGetValue(column, out var header))
                {
                    header = await TextAsync("column." + column, column, cancellationToken).ConfigureAwait(false);
                    headers[column] = header;
                }

                titles.Add(header);
            }

            tables.Add(new DossierTable(name, await TextAsync("table." + name, name, cancellationToken).ConfigureAwait(false), titles, rows));
        }

        return tables;
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken, params (string Name, object? Value)[] parameters)
    {
        var values = parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
        return await translator.TranslateAsync("transferPricing.dossier." + key, locale: null, values, cancellationToken).ConfigureAwait(false) ?? fallback;
    }
}
