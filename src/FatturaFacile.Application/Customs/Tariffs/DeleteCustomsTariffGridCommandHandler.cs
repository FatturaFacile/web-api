// <copyright file="DeleteCustomsTariffGridCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="DeleteCustomsTariffGridCommand"/>.</summary>
/// <param name="store">The grids.</param>
/// <param name="grids">The grid repository.</param>
/// <param name="rates">The rate repository.</param>
public sealed class DeleteCustomsTariffGridCommandHandler(CustomsTariffStore store, IRepository<CustomsTariffGrid> grids, IRepository<CustomsTariffGridRate> rates)
    : IRequestHandler<DeleteCustomsTariffGridCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCustomsTariffGridCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCustomsTariffGridCommand request, CancellationToken cancellationToken)
    {
        var grid = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        foreach (var rate in await store.RatesAsync(grid.Id, cancellationToken).ConfigureAwait(false))
        {
            rates.Remove(rate);
        }

        grids.Remove(grid);
        return Unit.Value;
    }
}
