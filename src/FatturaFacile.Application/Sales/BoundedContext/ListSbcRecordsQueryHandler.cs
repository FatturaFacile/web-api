// <copyright file="ListSbcRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Handles <see cref="ListSbcRecordsQuery{TDto}"/>: the records of the active tenant (the tenant filter of the
/// repository isolates them) through the grid engine.
/// </summary>
/// <typeparam name="TEntity">The record type.</typeparam>
/// <typeparam name="TDto">The response type.</typeparam>
/// <typeparam name="TListing">The listing rules of the record type.</typeparam>
/// <param name="records">The record repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSbcRecordsQueryHandler<TEntity, TDto, TListing>(IRepository<TEntity> records, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListSbcRecordsQuery<TDto>, GridResult<TDto>>
    where TEntity : class, IEntity
    where TListing : ISbcListing<TEntity>
{
    /// <inheritdoc/>
    public Task<GridResult<TDto>> Handle(ListSbcRecordsQuery<TDto> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            TListing.Order(records.Query()),
            TListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<TDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
