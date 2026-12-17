// <copyright file="GetCmmsParetoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Handles <see cref="GetCmmsParetoQuery"/>.</summary>
/// <param name="reader">The report reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCmmsParetoQueryHandler(CmmsReportReader reader, IDateTimeProvider clock) : IRequestHandler<GetCmmsParetoQuery, IReadOnlyList<CmmsParetoRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CmmsParetoRowDto>> Handle(GetCmmsParetoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CmmsParetoRowDto>> HandleCoreAsync(GetCmmsParetoQuery request, CancellationToken cancellationToken)
    {
        var (from, to) = CmmsReportRules.Period(request.Scope, clock.UtcNow);
        var all = await reader.AssetsAsync(cancellationToken).ConfigureAwait(false);
        var scope = CmmsReportReader.Scope(all, request.Scope.AssetId);
        var labels = all.ToDictionary(x => x.Id, x => x.Code + " - " + x.Name);
        var failures = (await reader.FailuresAsync(from, to, cancellationToken).ConfigureAwait(false))
            .Where(x => labels.ContainsKey(x.AssetId) && (scope?.Contains(x.AssetId) ?? true))
            .ToList();
        var byCause = string.Equals(request.By, "cause", StringComparison.Ordinal);
        var groups = failures
            .GroupBy(x => byCause ? x.Cause.ToUpperInvariant() : x.AssetId.ToString(), StringComparer.Ordinal)
            .Select(x => (First: x.First(), Count: x.Count(), Downtime: x.Sum(y => y.DowntimeMinutes)))
            .OrderByDescending(x => x.Count)
            .ThenByDescending(x => x.Downtime)
            .ToList();
        var cumulative = 0;
        var rows = new List<CmmsParetoRowDto>(groups.Count);
        foreach (var (first, count, downtime) in groups)
        {
            cumulative += count;
            rows.Add(new CmmsParetoRowDto(
                byCause ? null : first.AssetId,
                byCause ? first.Cause : labels[first.AssetId],
                count,
                downtime,
                Math.Round(cumulative * 100m / failures.Count, 1, MidpointRounding.AwayFromZero)));
        }

        return rows;
    }
}
