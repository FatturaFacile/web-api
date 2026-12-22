// <copyright file="RecordGelatoHaccpReadingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Handles <see cref="RecordGelatoHaccpReadingsCommand"/>.
/// </summary>
/// <param name="lots">The lots repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class RecordGelatoHaccpReadingsCommandHandler(
    IRepository<GelatoPasteurizationChurnLot> lots,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RecordGelatoHaccpReadingsCommand, GelatoLotDto>
{
    /// <inheritdoc/>
    public Task<GelatoLotDto> Handle(RecordGelatoHaccpReadingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoLotDto> HandleCoreAsync(RecordGelatoHaccpReadingsCommand request, CancellationToken cancellationToken)
    {

        var lot = await lots.GetByIdAsync(request.LotId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.LotNotFound();

        if (string.Equals(lot.Status, GelatoLotStatuses.Completed, StringComparison.Ordinal))
        {
            throw ArtisanalGelatoErrors.RuleViolation("A completed lot cannot receive more readings.");
        }

        var existing = ArtisanalGelatoJson.ReadList<GelatoHaccpReadingDto>(lot.HaccpReadingsJson);
        var added = (request.Readings.Value ?? [])
            .Select(r => new GelatoHaccpReadingDto(r.At!.Value, r.TemperatureCelsius!.Value, r.Phase))
            .ToList();

        List<GelatoHaccpReadingDto> all = [.. existing, .. added];
        var requiresPasteurization = string.Equals(lot.Kind, GelatoLotKinds.Base, StringComparison.Ordinal)
            || string.Equals(lot.Method, GelatoLotMethods.Direct, StringComparison.Ordinal);

        var evaluation = HaccpThermalCurveEvaluator.Evaluate(all, requiresPasteurization);

        lot.HaccpReadingsJson = ArtisanalGelatoJson.Serialize(all);
        lot.HaccpPassed = evaluation.Passed;
        lot.HaccpFindingsJson = ArtisanalGelatoJson.Serialize(evaluation.Findings);
        lots.Update(lot);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GelatoLotDto>(lot);
    }
}
