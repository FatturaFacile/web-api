// <copyright file="ListRetailTerminalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ListRetailTerminalsQuery"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="gridQuery">The grid execution.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetailTerminalsQueryHandler(IRepository<PosTerminal> terminals, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRetailTerminalsQuery, GridResult<RetailTerminalDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RetailTerminalDto>> Handle(ListRetailTerminalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RetailTerminalDto>> HandleCoreAsync(ListRetailTerminalsQuery request, CancellationToken cancellationToken)
    {
        var ordered = terminals.Query().OrderBy(t => t.TerminalCode).ThenBy(t => t.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RetailTerminalListings.Terminals, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RetailTerminalDto>);
    }
}
