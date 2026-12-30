// <copyright file="ListBulkOperationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="ListBulkOperationsQuery"/>.</summary>
/// <param name="operations">The operations.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="reader">The presenter.</param>
public sealed class ListBulkOperationsQueryHandler(IRepository<BulkOperation> operations, IGridQuery grid, BulkOperationReader reader) : IRequestHandler<ListBulkOperationsQuery, GridResult<BulkOperationDto>>
{
    private static readonly GridColumnMap<BulkOperation> Columns = new GridColumnMap<BulkOperation>()
        .Add("id", o => o.Id)
        .Add("type", o => o.Type)
        .Add("entity_type", o => o.EntityType)
        .Add("status", o => o.Status)
        .Add("file_name", o => o.FileName)
        .Add("total_rows", o => o.TotalRows)
        .Add("success_rows", o => o.SuccessRows)
        .Add("error_rows", o => o.ErrorRows)
        .Add("created_at", o => o.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<BulkOperationDto>> Handle(ListBulkOperationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BulkOperationDto>> HandleCoreAsync(ListBulkOperationsQuery request, CancellationToken cancellationToken)
    {
        var source = operations.Query();
        if (request.Type is { } type)
        {
            source = source.Where(o => o.Type == type);
        }

        if (request.Status is { } status)
        {
            source = source.Where(o => o.Status == status);
        }

        if (request.EntityType is { } entity)
        {
            source = source.Where(o => o.EntityType == entity);
        }

        var result = await grid.ExecuteAsync(source.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<BulkOperationDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<BulkOperationDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
