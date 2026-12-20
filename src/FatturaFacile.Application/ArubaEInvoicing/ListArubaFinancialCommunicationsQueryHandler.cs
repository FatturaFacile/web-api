// <copyright file="ListArubaFinancialCommunicationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaFinancialCommunicationsQuery"/>.</summary>
/// <param name="communications">The financial communications.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListArubaFinancialCommunicationsQueryHandler(IRepository<ArubaFinancialCommunication> communications, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListArubaFinancialCommunicationsQuery, GridResult<ArubaFinancialCommunicationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ArubaFinancialCommunicationDto>> Handle(ListArubaFinancialCommunicationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ArubaFinancialCommunicationDto>> HandleCoreAsync(ListArubaFinancialCommunicationsQuery request, CancellationToken cancellationToken)
    {
        var ordered = communications.Query().OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ArubaListings.FinancialCommunications, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ArubaFinancialCommunicationDto>);
    }
}
