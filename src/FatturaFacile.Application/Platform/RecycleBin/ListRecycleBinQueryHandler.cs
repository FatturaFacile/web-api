// <copyright file="ListRecycleBinQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Handles <see cref="ListRecycleBinQuery"/>.</summary>
/// <param name="store">The deleted records.</param>
public sealed class ListRecycleBinQueryHandler(IRecycleBinStore store) : IRequestHandler<ListRecycleBinQuery, GridPagedResult<RecycleBinRecordDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RecycleBinRecordDto>> Handle(ListRecycleBinQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<RecycleBinRecordDto>> HandleCoreAsync(ListRecycleBinQuery request, CancellationToken cancellationToken)
    {
        var type = request.Type!;
        var found = await store.PageAsync(type, request.Page ?? 1, request.PerPage ?? 25, cancellationToken).ConfigureAwait(false);
        var purgeable = RecycleBinCatalog.IsPurgeable(type);
        return new GridPagedResult<RecycleBinRecordDto>(
            [.. found.Items.Select(e => new RecycleBinRecordDto(e.Id, type, e.Label, e.DeletedAt, purgeable))],
            found.Total,
            found.CurrentPage,
            found.PerPage);
    }
}
