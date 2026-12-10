// <copyright file="ListEcommerceChannelsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Handles <see cref="ListEcommerceChannelsQuery"/>.
/// </summary>
/// <param name="channels">The channels.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="presenter">The channel presenter.</param>
public sealed class ListEcommerceChannelsQueryHandler(
    IRepository<EcommerceChannel> channels,
    IGridQuery gridQuery,
    EcommerceChannelPresenter presenter) : IRequestHandler<ListEcommerceChannelsQuery, GridResult<EcommerceChannelDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EcommerceChannelDto>> Handle(ListEcommerceChannelsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EcommerceChannelDto>> HandleCoreAsync(ListEcommerceChannelsQuery request, CancellationToken cancellationToken)
    {
        var source = channels.Query().OrderBy(c => c.Name);
        var result = await gridQuery.ExecuteAsync(source, EcommerceChannelGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<EcommerceChannelDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<EcommerceChannelDto>([.. page.Items.Select(c => presenter.Present(c))], page.Total, page.CurrentPage, page.PerPage));
    }
}
