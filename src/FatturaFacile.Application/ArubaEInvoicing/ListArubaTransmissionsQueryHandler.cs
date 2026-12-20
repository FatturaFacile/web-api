// <copyright file="ListArubaTransmissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaTransmissionsQuery"/>, newest invoice first.</summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListArubaTransmissionsQueryHandler(IRepository<ArubaTransmission> transmissions, IGridQuery gridQuery, ArubaTransmissionPresenter presenter)
    : IRequestHandler<ListArubaTransmissionsQuery, GridResult<ArubaTransmissionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ArubaTransmissionDto>> Handle(ListArubaTransmissionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ArubaTransmissionDto>> HandleCoreAsync(ListArubaTransmissionsQuery request, CancellationToken cancellationToken)
    {
        var direction = request.Direction;
        var query = transmissions.Query().Where(t => t.Direction == direction);
        if (request.Status is { } status)
        {
            query = query.Where(t => t.Status == status);
        }

        if (request.Search is { } search)
        {
            query = query.Where(ArubaListings.Search(search));
        }

        if (request.From is { } from)
        {
            query = query.Where(t => t.InvoiceDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(t => t.InvoiceDate <= to);
        }

        if (request.Imported is { } imported)
        {
            var wanted = string.Equals(imported, "1", StringComparison.Ordinal) || string.Equals(imported, "true", StringComparison.OrdinalIgnoreCase);
            query = wanted ? query.Where(t => t.ImportedAt != null) : query.Where(t => t.ImportedAt == null);
        }

        var ordered = query.OrderByDescending(t => t.InvoiceDate).ThenByDescending(t => t.CreatedAt).ThenBy(t => t.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ArubaListings.Transmissions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(presenter.Present);
    }
}
