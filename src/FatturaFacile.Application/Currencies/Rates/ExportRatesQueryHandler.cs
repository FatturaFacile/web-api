// <copyright file="ExportRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Writes the rates, superseded versions included.</summary>
/// <param name="rates">The rates.</param>
public sealed class ExportRatesQueryHandler(IRepository<ExchangeRate> rates) : IRequestHandler<ExportRatesQuery, RatesExportDto>
{
    private static readonly string[] Columns = ["base", "quote", "rate", "rate_type", "source", "valid_on", "is_derived", "version", "superseded", "owner", "reason", "contract_reference", "recorded_at"];

    /// <inheritdoc/>
    public Task<RatesExportDto> Handle(ExportRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static object?[] Row(ExchangeRate r) =>
    [
        r.Source,
        r.Target,
        RateFormat.Text(r.Rate),
        r.RateType,
        r.RateSource,
        r.EffectiveDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        r.IsDerived ? "yes" : "no",
        r.Version,
        r.SupersededBy is null ? "no" : "yes",
        r.TenantId is null ? "official" : "company",
        r.Reason,
        r.ContractReference,
        r.CreatedAt?.ToString("O", CultureInfo.InvariantCulture),
    ];

    private async Task<RatesExportDto> HandleCoreAsync(ExportRatesQuery request, CancellationToken cancellationToken)
    {
        _ = IsoDate.TryParse(request.From, out var from);
        _ = IsoDate.TryParse(request.To, out var to);
        var stored = await rates.ListAsync(r => r.EffectiveDate >= from && r.EffectiveDate <= to, cancellationToken).ConfigureAwait(false);
        var rows = stored
            .OrderBy(r => r.EffectiveDate)
            .ThenBy(r => r.Source, StringComparer.Ordinal)
            .ThenBy(r => r.Target, StringComparer.Ordinal)
            .ThenBy(r => r.RateType, StringComparer.Ordinal)
            .ThenBy(r => r.Version)
            .Select(Row)
            .ToList();
        var name = $"exchange-rates-{request.From}-{request.To}";
        if (string.Equals(request.Format, "xlsx", StringComparison.Ordinal))
        {
            var workbook = new XlsxWorkbookWriter().AddSheet("Exchange rates", Columns, rows).ToArray();
            return new RatesExportDto(name + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", workbook);
        }

        var csv = new CsvBuilder();
        csv.Row([.. Columns]);
        foreach (var row in rows)
        {
            csv.Row(row);
        }

        return new RatesExportDto(name + ".csv", "text/csv; charset=UTF-8", Encoding.UTF8.GetBytes(csv.ToString()));
    }
}
