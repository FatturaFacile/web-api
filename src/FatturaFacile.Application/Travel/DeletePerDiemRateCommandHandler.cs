// <copyright file="DeletePerDiemRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="DeletePerDiemRateCommand"/>.</summary>
/// <param name="rates">The per-diem rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePerDiemRateCommandHandler(IRepository<TravelPerDiemRate> rates, TravelActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePerDiemRateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePerDiemRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePerDiemRateCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureRateMaintainerAsync(cancellationToken).ConfigureAwait(false);
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.PerDiemRateNotFound();
        rates.Remove(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
