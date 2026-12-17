// <copyright file="DeleteForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="DeleteForecastCommand"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteForecastCommandHandler(IRepository<ManufacturingDemandForecast> forecasts, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteForecastCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteForecastCommand request, CancellationToken cancellationToken)
    {
        var forecast = await forecasts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlanningErrors.ForecastNotFound();
        forecasts.Remove(forecast);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
