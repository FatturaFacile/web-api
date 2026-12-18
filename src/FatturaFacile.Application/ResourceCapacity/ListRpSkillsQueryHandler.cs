// <copyright file="ListRpSkillsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpSkillsQuery"/>.</summary>
/// <param name="skills">The skills.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRpSkillsQueryHandler(
    IRepository<RpSkill> skills,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListRpSkillsQuery, GridResult<RpSkillDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RpSkillDto>> Handle(ListRpSkillsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RpSkillDto>> HandleCoreAsync(ListRpSkillsQuery request, CancellationToken cancellationToken)
    {
        var source = skills.Query();
        if (request.Category is { Length: > 0 } category)
        {
            source = source.Where(s => s.Category == category);
        }

        var ordered = source.OrderBy(s => s.Category).ThenBy(s => s.SkillName).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RpSkillColumns.Map, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RpSkillDto>);
    }
}
