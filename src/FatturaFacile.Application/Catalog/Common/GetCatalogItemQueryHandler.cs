// <copyright file="GetCatalogItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.Common;

/// <summary>
/// Handles <see cref="GetCatalogItemQuery{TEntity, TDto}"/>; a row hidden by the tenant filter is "not found".
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <typeparam name="TDto">The response type.</typeparam>
/// <param name="items">The repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCatalogItemQueryHandler<TEntity, TDto>(IRepository<TEntity> items, IMapper mapper)
    : IRequestHandler<GetCatalogItemQuery<TEntity, TDto>, TDto>
    where TEntity : class, IEntity
{
    /// <inheritdoc/>
    public Task<TDto> Handle(GetCatalogItemQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<TDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(typeof(TEntity).Name, id);
        return mapper.Map<TDto>(item);
    }
}
