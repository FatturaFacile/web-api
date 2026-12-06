// <copyright file="ListRetentionRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Handles <see cref="ListRetentionRulesQuery"/>.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="runs">The run log repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetentionRulesQueryHandler(IRepository<DataRetentionRule> rules, IRepository<RetentionRunLog> runs, IMapper mapper)
    : IRequestHandler<ListRetentionRulesQuery, RetentionRulesOverviewDto>
{
    /// <summary>
    /// The number of runs listed next to the rules.
    /// </summary>
    public const int RecentRunCount = 10;

    /// <inheritdoc/>
    public Task<RetentionRulesOverviewDto> Handle(ListRetentionRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<RetentionRulesOverviewDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var ruleRows = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var runRows = await runs.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return new RetentionRulesOverviewDto(
            [.. ruleRows.OrderBy(r => r.ModuleCode, StringComparer.Ordinal).Select(mapper.Map<DataRetentionRuleDto>)],
            [.. runRows.OrderByDescending(r => r.StartedAt).ThenBy(r => r.Id).Take(RecentRunCount).Select(mapper.Map<RetentionRunLogDto>)]);
    }
}
