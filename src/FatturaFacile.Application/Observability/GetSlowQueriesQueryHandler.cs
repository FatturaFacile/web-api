// <copyright file="GetSlowQueriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetSlowQueriesQuery"/>.</summary>
/// <param name="captures">The captures.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSlowQueriesQueryHandler(IRepository<SlowQueryCapture> captures, IQueryExecutor executor, IDateTimeProvider clock) : IRequestHandler<GetSlowQueriesQuery, IReadOnlyList<SlowQueryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SlowQueryDto>> Handle(GetSlowQueriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JsonElement? Json(string? value)
    {
        if (value is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(value);
        return document.RootElement.Clone();
    }

    private async Task<IReadOnlyList<SlowQueryDto>> HandleCoreAsync(GetSlowQueriesQuery request, CancellationToken cancellationToken)
    {
        var since = clock.UtcNow.AddHours(-request.Window.HoursOr(24));
        var recent = captures.Query().Where(c => c.CapturedAt >= since);
        var groups = await executor.ToListAsync(
            recent.GroupBy(c => new { c.Fingerprint, c.Kind })
                .Select(g => new
                {
                    g.Key.Fingerprint,
                    g.Key.Kind,
                    Captures = g.Count(),
                    Total = g.Sum(c => c.ExecutionCount),
                    Average = g.Average(c => c.DurationMs),
                    Max = g.Max(c => c.DurationMs),
                    Last = g.Max(c => c.CapturedAt),
                })
                .OrderByDescending(g => g.Max)
                .Take(request.Window.RowLimit()),
            cancellationToken).ConfigureAwait(false);
        var result = new List<SlowQueryDto>(groups.Count);
        foreach (var group in groups)
        {
            var same = recent.Where(c => c.Fingerprint == group.Fingerprint);
            var worst = (await executor.ToListAsync(same.Where(c => c.Kind == group.Kind).OrderByDescending(c => c.DurationMs).Take(1), cancellationToken).ConfigureAwait(false))[0];
            var repeated = await executor.ToListAsync(same.Where(c => c.Kind == SlowQueryKinds.NPlusOne).OrderByDescending(c => c.ExecutionCount).Take(1), cancellationToken).ConfigureAwait(false);
            result.Add(new SlowQueryDto
            {
                Fingerprint = group.Fingerprint,
                Sql = worst.SqlText,
                Kind = group.Kind,
                Executions = string.Equals(group.Kind, SlowQueryKinds.NPlusOne, StringComparison.Ordinal) ? group.Total : group.Captures,
                AvgMs = Math.Round(group.Average, 3, MidpointRounding.ToEven),
                MaxMs = Math.Round(group.Max, 3, MidpointRounding.ToEven),
                LastCapturedAt = group.Last,
                TenantId = worst.TenantId,
                TraceId = worst.TraceId,
                OriginType = worst.OriginType,
                Origin = worst.Origin,
                NPlusOne = repeated.Count > 0,
                NPlusOneCount = repeated.Count > 0 ? repeated[0].ExecutionCount : 0,
                PlanStatus = worst.PlanStatus,
                Plan = Json(worst.PlanJson),
                SuggestedIndexes = worst.SuggestedIndexesJson is null ? [] : JsonSerializer.Deserialize<List<IndexSuggestionDto>>(worst.SuggestedIndexesJson) ?? [],
            });
        }

        return result;
    }
}
