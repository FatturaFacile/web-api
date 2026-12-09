// <copyright file="GetUsageAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// Handles <see cref="GetUsageAuditQuery"/> (Laravel "GetAiUsageAndAuditHandler"): the telemetry by provider, the page of the audit
/// trail of the period (newest first) and, when asked, the verification of the hash chain.
/// </summary>
/// <param name="usage">The usage log.</param>
/// <param name="trails">The audit trail.</param>
/// <param name="auditor">The auditor, which verifies the chain.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetUsageAuditQueryHandler(
    IRepository<AiUsageLog> usage,
    IRepository<AiAuditTrail> trails,
    AiAuditor auditor,
    IGridQuery gridQuery,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<GetUsageAuditQuery, UsageAuditListing>
{
    private const int CostDecimals = 4;

    /// <inheritdoc/>
    public Task<UsageAuditListing> Handle(GetUsageAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static UsageSummaryDto Summarize(IReadOnlyList<UsageRow> rows)
    {
        var byProvider = rows
            .GroupBy(r => r.Provider, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new UsageProviderDto(
                g.Key,
                g.Count(),
                g.Sum(r => (long)r.PromptTokens),
                g.Sum(r => (long)r.CompletionTokens),
                g.Sum(r => (long)r.TotalTokens),
                Math.Round(g.Sum(r => r.CostUsd), CostDecimals, MidpointRounding.AwayFromZero),
                g.Count(r => r.CacheHit),
                g.Count(r => !string.Equals(r.Status, AiUsageLog.StatusOk, StringComparison.Ordinal))))
            .ToList();
        return new UsageSummaryDto(byProvider, byProvider.Sum(p => p.TotalTokens), Math.Round(byProvider.Sum(p => p.CostUsd), CostDecimals, MidpointRounding.AwayFromZero));
    }

    private async Task<UsageAuditListing> HandleCoreAsync(GetUsageAuditQuery query, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var from = UsageAuditPeriod.TryParseDay(query.From, out var start)
            ? start
            : new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var last = UsageAuditPeriod.TryParseDay(query.To, out var end) ? end : now.Date;
        var until = last.AddDays(1);
        var rows = await executor
            .ToListAsync(
                usage.Query()
                    .Where(l => l.CreatedAt >= from && l.CreatedAt < until)
                    .Select(l => new UsageRow(l.Provider, l.PromptTokens, l.CompletionTokens, l.TotalTokens, l.CostUsd, l.CacheHit, l.Status)),
                cancellationToken)
            .ConfigureAwait(false);
        var selection = trails.Query().Where(t => t.CreatedAt >= from && t.CreatedAt < until);
        var eventType = string.IsNullOrWhiteSpace(query.EventType) ? null : query.EventType;
        if (eventType is not null)
        {
            selection = selection.Where(t => t.EventType == eventType);
        }

        var result = await gridQuery
            .ExecuteAsync(selection.OrderByDescending(t => t.Sequence), AuditListing.Columns, query.Grid, page => page, cancellationToken)
            .ConfigureAwait(false);
        var chain = UsageAuditPeriod.IsTrue(query.VerifyChain) ? await auditor.VerifyAsync(cancellationToken).ConfigureAwait(false) : null;
        return new UsageAuditListing(
            new AuditPeriodDto(from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), last.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            Summarize(rows),
            chain,
            Present(result));
    }

    private GridResult<AuditEntryDto> Present(GridResult<AiAuditTrail> result)
    {
        if (result.Values is { } values)
        {
            return GridResult.FromValues<AuditEntryDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(mapper.Map<AuditEntryDto>).ToList();
        return GridResult.FromPage(new GridPagedResult<AuditEntryDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }

    private sealed record UsageRow(string Provider, int PromptTokens, int CompletionTokens, int TotalTokens, decimal CostUsd, bool CacheHit, string Status);
}
