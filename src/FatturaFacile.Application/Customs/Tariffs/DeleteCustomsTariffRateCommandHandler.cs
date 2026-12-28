// <copyright file="DeleteCustomsTariffRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="DeleteCustomsTariffRateCommand"/>.</summary>
/// <param name="store">The grids.</param>
/// <param name="rates">The rate repository.</param>
public sealed class DeleteCustomsTariffRateCommandHandler(CustomsTariffStore store, IRepository<CustomsTariffGridRate> rates)
    : IRequestHandler<DeleteCustomsTariffRateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCustomsTariffRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCustomsTariffRateCommand request, CancellationToken cancellationToken)
    {
        var grid = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rate = await rates.GetByIdAsync(request.RateId, cancellationToken).ConfigureAwait(false);
        if (rate is not { IsDeleted: false } || rate.TariffGridId != grid.Id)
        {
            throw CustomsErrors.TariffRateNotFound();
        }

        rates.Remove(rate);
        return Unit.Value;
    }
}
