// <copyright file="ListApiKeysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations;

/// <summary>Handles <see cref="ListApiKeysQuery"/>, newest first.</summary>
/// <param name="keys">The keys.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListApiKeysQueryHandler(IRepository<ApiKey> keys, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListApiKeysQuery, GridResult<ApiKeyDto>>
{
    private static readonly GridColumnMap<ApiKey> Columns = new GridColumnMap<ApiKey>()
        .Add("id", k => k.Id)
        .Add("name", k => k.Name)
        .Add("prefix", k => k.Prefix)
        .Add("status", k => k.RevokedAt != null ? ApiKeyStatuses.Revoked : ApiKeyStatuses.Active)
        .Add("expires_at", k => k.ExpiresAt)
        .Add("last_used_at", k => k.LastUsedAt)
        .Add("created_at", k => k.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ApiKeyDto>> Handle(ListApiKeysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ApiKeyDto>> HandleCoreAsync(ListApiKeysQuery request, CancellationToken cancellationToken)
    {
        var source = keys.Query().OrderByDescending(k => k.CreatedAt).ThenByDescending(k => k.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<ApiKeyDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ApiKeyDto>([.. page.Items.Select(mapper.Map<ApiKeyDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
