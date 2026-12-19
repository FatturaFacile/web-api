// <copyright file="ListTeamsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="ListTeamsQuery"/>.</summary>
/// <param name="teams">The teams.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTeamsQueryHandler(IRepository<Team> teams, IGridQuery gridQuery) : IRequestHandler<ListTeamsQuery, GridResult<TeamDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TeamDto>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TeamDto>> HandleCoreAsync(ListTeamsQuery request, CancellationToken cancellationToken)
    {
        var query = teams.Query().OrderBy(x => x.Name).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TalentListing.Teams, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(TalentViews.TeamOf);
    }
}
