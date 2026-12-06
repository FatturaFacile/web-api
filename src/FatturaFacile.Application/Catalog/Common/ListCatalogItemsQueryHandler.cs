// <copyright file="ListCatalogItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.Common;

/// <summary>
/// Handles <see cref="ListCatalogItemsQuery{TEntity, TDto}"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <typeparam name="TDto">The response type.</typeparam>
/// <param name="items">The repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCatalogItemsQueryHandler<TEntity, TDto>(IRepository<TEntity> items, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListCatalogItemsQuery<TEntity, TDto>, IReadOnlyList<TDto>>
    where TEntity : class, IEntity
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TDto>> Handle(ListCatalogItemsQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<TDto>> HandleCoreAsync(ListCatalogItemsQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(items.Query().OrderBy(request.OrderBy), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<TDto>)];
    }
}
