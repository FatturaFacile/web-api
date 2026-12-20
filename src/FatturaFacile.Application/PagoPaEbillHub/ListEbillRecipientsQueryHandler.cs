// <copyright file="ListEbillRecipientsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="ListEbillRecipientsQuery"/>.</summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEbillRecipientsQueryHandler(IRepository<EbillRecipientSubscription> subscriptions, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListEbillRecipientsQuery, GridResult<EbillSubscriptionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EbillSubscriptionDto>> Handle(ListEbillRecipientsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EbillSubscriptionDto>> HandleCoreAsync(ListEbillRecipientsQuery request, CancellationToken cancellationToken)
    {
        var ordered = subscriptions.Query().OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, EbillHubListings.Recipients, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<EbillSubscriptionDto>);
    }
}
