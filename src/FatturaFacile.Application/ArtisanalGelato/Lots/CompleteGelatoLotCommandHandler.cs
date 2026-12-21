// <copyright file="CompleteGelatoLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Handles <see cref="CompleteGelatoLotCommand"/>.
/// </summary>
/// <param name="lots">The lots repository.</param>
/// <param name="clock">The date/time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class CompleteGelatoLotCommandHandler(
    IRepository<GelatoPasteurizationChurnLot> lots,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CompleteGelatoLotCommand, GelatoLotDto>
{
    /// <inheritdoc/>
    public Task<GelatoLotDto> Handle(CompleteGelatoLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoLotDto> HandleCoreAsync(CompleteGelatoLotCommand request, CancellationToken cancellationToken)
    {

        var lot = await lots.GetByIdAsync(request.LotId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.LotNotFound();

        if (string.Equals(lot.Status, GelatoLotStatuses.Completed, StringComparison.Ordinal))
        {
            throw ArtisanalGelatoErrors.RuleViolation("The lot is already completed.");
        }

        if (lot.HaccpPassed != true)
        {
            throw ArtisanalGelatoErrors.RuleViolation("The HACCP thermal curve must pass before the lot can be completed.");
        }

        decimal? overrun = null;
        if (request.GelatoVolumeLiters.Value is { } gelatoLiters && gelatoLiters > 0m && lot.MixVolumeLiters > 0m)
        {
            overrun = GelatoMath.OverrunPercent(gelatoLiters, lot.MixVolumeLiters);
        }

        var utcNow = clock.UtcNow;
        lot.Status = GelatoLotStatuses.Completed;
        lot.GelatoVolumeLiters = request.GelatoVolumeLiters.Value;
        lot.OverrunPercent = overrun;
        lot.YieldGrams = request.YieldGrams.Value;
        lot.YieldTubs = request.YieldTubs.Value;
        lot.AgingMinutes = request.AgingMinutes.Value;
        lot.AgedSince = string.Equals(lot.Kind, GelatoLotKinds.Base, StringComparison.Ordinal) ? utcNow : null;
        lot.CompletedAt = utcNow;
        lots.Update(lot);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GelatoLotDto>(lot);
    }
}
