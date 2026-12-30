// <copyright file="ListOmniThreadMessagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListOmniThreadMessagesQuery"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="threads">The conversation rules.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOmniThreadMessagesQueryHandler(IRepository<OmniMessage> messages, OmniThreads threads, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOmniThreadMessagesQuery, GridResult<OmniMessageDto>>
{
    private static readonly GridColumnMap<OmniMessage> Columns = new GridColumnMap<OmniMessage>()
        .Add("id", m => m.Id)
        .Add("direction", m => m.Direction)
        .Add("delivery_status", m => m.DeliveryStatus)
        .Add("created_at", m => m.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OmniMessageDto>> Handle(ListOmniThreadMessagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OmniMessageDto>> HandleCoreAsync(ListOmniThreadMessagesQuery request, CancellationToken cancellationToken)
    {
        _ = await threads.RequireAsync(request.ThreadId, cancellationToken).ConfigureAwait(false);
        var source = messages.Query().Where(m => m.ThreadId == request.ThreadId).OrderBy(m => m.CreatedAt).ThenBy(m => m.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OmniMessageDto>(result.Values!);
        }

        var page = result.Page!;
        var items = page.Items.Select(mapper.Map<OmniMessageDto>).ToList();
        return GridResult.FromPage(new GridPagedResult<OmniMessageDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
