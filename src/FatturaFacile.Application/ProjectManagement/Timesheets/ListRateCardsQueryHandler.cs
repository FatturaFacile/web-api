// <copyright file="ListRateCardsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ListRateCardsQuery"/>.</summary>
/// <param name="cards">The rate cards.</param>
/// <param name="gridQuery">The grid runner.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRateCardsQueryHandler(IRepository<PrjRateCard> cards, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRateCardsQuery, GridResult<RateCardDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RateCardDto>> Handle(ListRateCardsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RateCardDto>> HandleCoreAsync(ListRateCardsQuery request, CancellationToken cancellationToken)
    {
        var query = cards.Query();
        if (request.ProjectId is { } project)
        {
            query = query.Where(c => c.ProjectId == project);
        }

        if (request.UserId is { } person)
        {
            query = query.Where(c => c.UserId == person);
        }

        // Identifiers are UUIDv7, so their order is the order of creation.
        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(c => c.Id), TimeEntryListing.RateCards, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RateCardDto>);
    }
}
