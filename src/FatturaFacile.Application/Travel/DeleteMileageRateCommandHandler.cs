// <copyright file="DeleteMileageRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="DeleteMileageRateCommand"/>.</summary>
/// <param name="rates">The mileage rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMileageRateCommandHandler(IRepository<TravelMileageRate> rates, TravelActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMileageRateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteMileageRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteMileageRateCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureRateMaintainerAsync(cancellationToken).ConfigureAwait(false);
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.MileageRateNotFound();
        rates.Remove(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
