// <copyright file="ListOmniAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListOmniAccountsQuery"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOmniAccountsQueryHandler(IRepository<OmniMessagingAccount> accounts, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOmniAccountsQuery, GridResult<OmniAccountDto>>
{
    private static readonly GridColumnMap<OmniMessagingAccount> Columns = new GridColumnMap<OmniMessagingAccount>()
        .Add("id", a => a.Id)
        .Add("display_name", a => a.DisplayName)
        .Add("channel_type", a => a.ChannelType)
        .Add("is_active", a => a.IsActive)
        .Add("created_at", a => a.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OmniAccountDto>> Handle(ListOmniAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OmniAccountDto>> HandleCoreAsync(ListOmniAccountsQuery request, CancellationToken cancellationToken)
    {
        var filtered = accounts.Query();
        if (!string.IsNullOrEmpty(request.ChannelType))
        {
            filtered = filtered.Where(a => a.ChannelType == request.ChannelType);
        }

        if (request.IsActive is { } active)
        {
            filtered = filtered.Where(a => a.IsActive == active);
        }

        var source = filtered.OrderBy(a => a.DisplayName).ThenBy(a => a.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OmniAccountDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OmniAccountDto>([.. page.Items.Select(mapper.Map<OmniAccountDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
