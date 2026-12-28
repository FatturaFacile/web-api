// <copyright file="ListRecipientsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ListRecipientsQuery"/>.</summary>
/// <param name="profiles">The recipients.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRecipientsQueryHandler(IRepository<RecipientProfile> profiles, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRecipientsQuery, GridResult<RecipientDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RecipientDto>> Handle(ListRecipientsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RecipientDto>> HandleCoreAsync(ListRecipientsQuery request, CancellationToken cancellationToken)
    {
        var ordered = profiles.Query().OrderBy(p => p.DisplayName).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RecipientListings.Recipients, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RecipientDto>);
    }
}
