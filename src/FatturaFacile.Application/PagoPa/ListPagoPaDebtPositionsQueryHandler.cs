// <copyright file="ListPagoPaDebtPositionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ListPagoPaDebtPositionsQuery"/>.</summary>
/// <param name="positions">The debt positions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="reader">The reader.</param>
public sealed class ListPagoPaDebtPositionsQueryHandler(IRepository<PagoPaDebtPosition> positions, IGridQuery gridQuery, PagoPaDebtPositionReader reader)
    : IRequestHandler<ListPagoPaDebtPositionsQuery, GridResult<PagoPaDebtPositionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PagoPaDebtPositionDto>> Handle(ListPagoPaDebtPositionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PagoPaDebtPositionDto>> HandleCoreAsync(ListPagoPaDebtPositionsQuery request, CancellationToken cancellationToken)
    {
        var ordered = positions.Query().OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PagoPaListings.DebtPositions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = result.Page is { } page
            ? await reader.PresentAsync([.. page.Items], withDetails: false, cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, PagoPaDebtPositionDto>();
        return result.Map(p => presented[p.Id]);
    }
}
