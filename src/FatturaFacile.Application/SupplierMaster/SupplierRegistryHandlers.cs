// <copyright file="SupplierRegistryHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.VatCompliance;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Lists and exports the supplier registry.</summary>
/// <param name="registry">The registry.</param>
/// <param name="translator">The translator.</param>
/// <param name="pdf">The PDF renderer.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierRegistryHandlers(
    SupplierRegistry registry,
    ITranslator translator,
    ITabularPdfRenderer pdf,
    Abstractions.ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ListSupplierRegistryQuery, RegistryPage>,
      IRequestHandler<ExportSupplierRegistryQuery, ExportFile>
{
    private const int DefaultPerPage = 25;

    private static readonly string[] Columns =
    [
        "code", "company_name", "country", "supplier_type", "status", "uid", "vat_number", "partita_iva", "codice_fiscale",
        "iban", "qr_iban", "rating_score", "rating_tier", "po_blocked",
    ];

    /// <inheritdoc/>
    public Task<RegistryPage> Handle(ListSupplierRegistryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListSupplierRegistryCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ExportFile> Handle(ExportSupplierRegistryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExportSupplierRegistryCoreAsync(request, cancellationToken);
    }

    private static string Neutralize(string value) =>
        value.Length > 0 && "=+-@\t\r".Contains(value[0], StringComparison.Ordinal) ? "'" + value : value;

    private static IReadOnlyList<string> Line(RegistryRow r, string yes, string no) =>
    [
        r.SupplierCode,
        r.CompanyName,
        r.CountryCode,
        r.SupplierType ?? string.Empty,
        r.MasterStatus,
        r.UidNumber ?? string.Empty,
        r.VatNumber ?? string.Empty,
        r.PartitaIva ?? string.Empty,
        r.CodiceFiscale ?? string.Empty,
        r.Iban ?? string.Empty,
        r.IsQrIban ? yes : no,
        r.RatingScore?.ToString("0.00", CultureInfo.InvariantCulture) ?? string.Empty,
        r.RatingTier ?? string.Empty,
        r.PoBlocked ? yes : no,
    ];

    private static string Describe(RegistryFilter filter)
    {
        var parts = new (string Name, string? Value)[]
        {
            ("country", filter.Country),
            ("qualification_status", filter.QualificationStatus),
            ("rating_tier", filter.RatingTier),
            ("certification", filter.Certification),
            ("po_blocked", filter.PoBlocked == true ? "true" : null),
            ("search", filter.Search),
        };
        var text = string.Join(", ", parts.Where(p => !string.IsNullOrEmpty(p.Value)).Select(p => p.Name + "=" + p.Value));
        return text.Length == 0 ? "-" : text;
    }

    private async Task<string> LabelAsync(string key, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("supplier_master.export." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key;

    private async Task<RegistryPage> ListSupplierRegistryCoreAsync(ListSupplierRegistryQuery request, CancellationToken cancellationToken)
    {
        var rows = await registry.RowsAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        var perPage = request.PerPage ?? DefaultPerPage;
        var page = request.Page ?? 1;
        var last = Math.Max(1, (rows.Count + perPage - 1) / perPage);
        return new RegistryPage([.. rows.Skip((page - 1) * perPage).Take(perPage)], new RegistryMeta(page, perPage, rows.Count, last));
    }

    private async Task<ExportFile> ExportSupplierRegistryCoreAsync(ExportSupplierRegistryQuery request, CancellationToken cancellationToken)
    {
        var rows = await registry.RowsAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        var headers = new List<string>(Columns.Length);
        foreach (var column in Columns)
        {
            headers.Add(await LabelAsync(column, cancellationToken).ConfigureAwait(false));
        }

        var yes = await LabelAsync("yes", cancellationToken).ConfigureAwait(false);
        var no = await LabelAsync("no", cancellationToken).ConfigureAwait(false);
        var lines = rows.Select(r => Line(r, yes, no)).ToList();
        var title = await LabelAsync("title", cancellationToken).ConfigureAwait(false);
        var stamp = clock.UtcNow;
        var meta = string.Create(
            CultureInfo.InvariantCulture,
            $"{await LabelAsync("generated_at", cancellationToken).ConfigureAwait(false)} {stamp:O} - {await LabelAsync("generated_by", cancellationToken).ConfigureAwait(false)} {currentUser.Email} - {await LabelAsync("filters", cancellationToken).ConfigureAwait(false)} {Describe(request.Filter)}");
        var name = string.Create(CultureInfo.InvariantCulture, $"supplier-registry-{stamp:yyyyMMdd-HHmmss}.{request.Format}");
        switch (request.Format)
        {
            case "xlsx":
                var keys = Columns;
                var table = lines
                    .Select(l => (IReadOnlyDictionary<string, object?>)keys.Select((k, i) => (k, l[i])).ToDictionary(p => p.k, p => (object?)p.Item2, StringComparer.Ordinal))
                    .ToList();
                return new ExportFile(AttXlsxWriter.Write(headers, keys, table), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name);
            case "pdf":
                var document = new TabularPdfDocument(title, meta, headers, lines, []);
                return new ExportFile(await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false), "application/pdf", name);
            default:
                var csv = new CsvBuilder();
                csv.Row(title);
                csv.Row(meta);
                csv.Row([.. headers]);
                foreach (var line in lines)
                {
                    csv.Row([.. line.Select(Neutralize)]);
                }

                return new ExportFile([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())], "text/csv; charset=UTF-8", name);
        }
    }
}
