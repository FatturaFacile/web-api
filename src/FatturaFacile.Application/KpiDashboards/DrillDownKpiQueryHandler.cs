// <copyright file="DrillDownKpiQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Handles <see cref="DrillDownKpiQuery"/>; compensation fields are masked without the grant.</summary>
/// <param name="session">The request context.</param>
/// <param name="sources">The source documents.</param>
public sealed class DrillDownKpiQueryHandler(KpiSession session, KpiDrillDownSources sources) : IRequestHandler<DrillDownKpiQuery, KpiDrillDownResult>
{
    private const int DefaultPerPage = 25;
    private const int ExportLimit = 5000;

    private static readonly string[] CompensationFields = ["hourly_cost_rate", "total_labor_cost", "base_annual_salary"];

    /// <inheritdoc/>
    public Task<KpiDrillDownResult> Handle(DrillDownKpiQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Mask(IReadOnlyDictionary<string, object?> row) =>
        row.ToDictionary(c => c.Key, c => CompensationFields.Contains(c.Key, StringComparer.Ordinal) ? null : c.Value, StringComparer.Ordinal);

    private static Dictionary<string, object> LinkQuery(KpiFilter filter, KpiSegment segment)
    {
        Dictionary<string, object> query = new(StringComparer.Ordinal) { ["from"] = filter.From, ["to"] = filter.To };
        if (filter.CompanyIds.Count > 0)
        {
            query["company_ids"] = filter.CompanyIds;
        }

        if (filter.CostCenterIds.Count > 0)
        {
            query["cost_center_ids"] = filter.CostCenterIds;
        }

        foreach (var (key, value) in segment.Values())
        {
            query[key] = value;
        }

        return query;
    }

    private static ReadOnlyMemory<byte> Csv(IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows) =>
        AnalyticsCsv.Write(columns, rows.Select(r => (IReadOnlyList<object?>)[.. columns.Select(c => r.GetValueOrDefault(c))]));

    private async Task<KpiDrillDownResult> HandleCoreAsync(DrillDownKpiQuery request, CancellationToken cancellationToken)
    {
        var kpi = KpiCatalogue.Find(request.Kpi) ?? throw KpiErrors.UnknownKpi();
        var access = await session.AccessAsync(cancellationToken).ConfigureAwait(false);
        if (!access.CanOpen(kpi.Role))
        {
            throw KpiErrors.AccessDenied();
        }

        var filter = await session.FilterAsync(request.Filter, access, cancellationToken).ConfigureAwait(false);
        var source = await sources.ReadAsync(kpi, filter, request.Segment, cancellationToken).ConfigureAwait(false);
        var export = request.Export is not null;
        var perPage = export ? ExportLimit : request.PerPage ?? DefaultPerPage;
        var page = export ? 1 : request.Page ?? 1;
        var total = source.Rows.Count;
        var rows = source.Rows
            .Skip((int)Math.Min(int.MaxValue, (page - 1L) * perPage))
            .Take(perPage)
            .Select(r => access.SeesCompensation ? r : Mask(r))
            .ToList();

        var result = new KpiDrillDownDto(
            kpi.Code,
            kpi.SourceDocumentType,
            [kpi.Role.ToUpperInvariant(), kpi.Code, .. request.Segment.Values().Select(v => v.Key + ": " + v.Value), "currency: " + filter.Currency],
            source.Columns,
            rows,
            new KpiPaginationDto(page, perPage, total, Math.Max(1, (int)Math.Ceiling(total / (double)perPage))),
            new KpiDeepLinkDto(source.Route, LinkQuery(filter, request.Segment)));
        return new KpiDrillDownResult(result, export ? Csv(source.Columns, rows) : (ReadOnlyMemory<byte>?)null);
    }
}
