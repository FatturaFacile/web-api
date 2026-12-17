// <copyright file="GetCopqAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>Handles <see cref="GetCopqAnalyticsQuery"/>.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="investigationReports">The 8D reports.</param>
public sealed class GetCopqAnalyticsQueryHandler(
    IRepository<QualityNonconformity> records,
    IRepository<QualityInspection> inspections,
    IRepository<QmcEightDReport> investigationReports) : IRequestHandler<GetCopqAnalyticsQuery, CopqAnalyticsDto>
{
    private const int Top = 10;

    /// <inheritdoc />
    public Task<CopqAnalyticsDto> Handle(GetCopqAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? SupplierOf(QualityNonconformity record) =>
        record.SupplierId ?? (string.Equals(record.Source, NcrVocabulary.SupplierSource, StringComparison.Ordinal) ? record.ContactId : null);

    private static DateOnly? Day(DateTime? moment) => moment is { } value ? DateOnly.FromDateTime(value) : null;

    private static bool Within(DateOnly? day, DateOnly? from, DateOnly? to) => (from is null || day >= from) && (to is null || day <= to);

    private static bool Matches(Guid? wanted, Guid? actual) => wanted is null || wanted == actual;

    private static decimal Cost(IEnumerable<QualityNonconformity> rows) => rows.Sum(r => r.NonQualityCost ?? 0m);

    private static IEnumerable<CopqGroupDto> Group(IEnumerable<QualityNonconformity> rows, Func<QualityNonconformity, string> key) =>
        rows.GroupBy(key, StringComparer.Ordinal).Select(g => new CopqGroupDto(g.Key, g.Count(), Cost(g)));

    private static IReadOnlyList<CopqGroupDto> Costliest(IEnumerable<QualityNonconformity> rows, Func<QualityNonconformity, string> key) =>
        [.. Group(rows, key).OrderByDescending(g => g.TotalCopq).ThenBy(g => g.Key, StringComparer.Ordinal).Take(Top)];

    private async Task<CopqAnalyticsDto> HandleCoreAsync(GetCopqAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var from = AnalyticsRules.Day(request.From);
        var to = AnalyticsRules.Day(request.To);
        var productId = AnalyticsRules.Id(request.ProductId);
        var supplierId = AnalyticsRules.Id(request.SupplierId);

        var all = await records.ListAsync(r => r.Status != QualityVocabulary.Cancelled, cancellationToken).ConfigureAwait(false);
        var rows = all
            .Where(r => Within(r.DetectedAt, from, to) && Matches(productId, r.ProductId) && Matches(supplierId, SupplierOf(r)))
            .ToList();
        var completed = (await inspections.ListAsync(i => i.Status == QualityInspectionVocabulary.Completed, cancellationToken).ConfigureAwait(false))
            .Where(i => Within(Day(i.CompletedAt), from, to) && Matches(productId, i.ProductId))
            .ToList();
        var active = QmcVocabulary.ActiveEightDStatuses;
        var investigations = await investigationReports.CountAsync(a => active.Contains(a.Status), cancellationToken).ConfigureAwait(false);
        var passed = completed.Count(i => string.Equals(i.Result, QualityInspectionVocabulary.Pass, StringComparison.Ordinal));

        var kpis = new CopqKpisDto(
            Cost(rows),
            all.Count(r => !string.Equals(r.Status, QualityVocabulary.Closed, StringComparison.Ordinal)),
            investigations,
            completed.Count == 0 ? null : Math.Round(100m * passed / completed.Count, 2, MidpointRounding.AwayFromZero),
            completed.Count,
            Math.Round(rows.Where(r => r.IsQuarantined).Sum(r => (r.AffectedQuantity ?? 0m) * r.UnitCost), 2, MidpointRounding.AwayFromZero));
        var breakdown = new CopqBreakdownDto(
            rows.Sum(r => r.ScrapCost),
            rows.Sum(r => r.ReworkLaborCost + r.ReworkMaterialCost),
            rows.Sum(r => r.AdminCost),
            rows.Sum(r => r.ReturnCost));
        return new CopqAnalyticsDto(
            kpis,
            breakdown,
            [.. Group(rows, r => r.DetectedAt.ToString("yyyy-MM", CultureInfo.InvariantCulture)).OrderBy(g => g.Key, StringComparer.Ordinal)],
            [.. Group(rows, r => r.Severity).OrderByDescending(g => g.TotalCopq).ThenBy(g => g.Key, StringComparer.Ordinal)],
            [.. Group(rows, r => NcrVocabulary.SourceTypeOf(r.Source)).OrderByDescending(g => g.TotalCopq).ThenBy(g => g.Key, StringComparer.Ordinal)],
            [.. Group(rows, r => r.Disposition).OrderByDescending(g => g.TotalCopq).ThenBy(g => g.Key, StringComparer.Ordinal)],
            Costliest(rows.Where(r => r.ProductId is not null), r => r.ProductId!.Value.ToString("D")),
            Costliest(rows.Where(r => SupplierOf(r) is not null), r => SupplierOf(r)!.Value.ToString("D")));
    }
}
