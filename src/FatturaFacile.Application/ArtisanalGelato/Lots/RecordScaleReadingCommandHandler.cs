// <copyright file="RecordScaleReadingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Handles <see cref="RecordScaleReadingCommand"/>.
/// </summary>
/// <param name="readings">The scale readings repository.</param>
/// <param name="scalePort">The connected scale port.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class RecordScaleReadingCommandHandler(
    IRepository<GelatoScaleReading> readings,
    IScalePort scalePort,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RecordScaleReadingCommand, GelatoScaleReadingDto>
{
    /// <inheritdoc/>
    public Task<GelatoScaleReadingDto> Handle(RecordScaleReadingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoScaleReadingDto> HandleCoreAsync(RecordScaleReadingCommand request, CancellationToken cancellationToken)
    {
        var manual = request.Grams.Value;
        var grams = manual ?? scalePort.Read(request.Device.Value)
            ?? throw ArtisanalGelatoErrors.RuleViolation("The scale has no stable reading: type the weight.");

        var entity = new GelatoScaleReading
        {
            LotId = request.LotId.Value,
            IngredientId = request.IngredientId.Value,
            Grams = grams,
            Source = manual.HasValue ? "manual" : scalePort.Source,
            Device = request.Device.Value,
            ReadAt = new DateTimeOffset(clock.UtcNow, TimeSpan.Zero),
        };

        await readings.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return mapper.Map<GelatoScaleReadingDto>(entity);
    }
}
