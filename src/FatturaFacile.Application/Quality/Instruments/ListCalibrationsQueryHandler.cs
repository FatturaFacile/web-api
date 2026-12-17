// <copyright file="ListCalibrationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="ListCalibrationsQuery"/>.</summary>
/// <param name="book">The instrument book.</param>
/// <param name="calibrations">The calibrations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCalibrationsQueryHandler(InstrumentBook book, IRepository<QualityCalibration> calibrations, IMapper mapper) : IRequestHandler<ListCalibrationsQuery, IReadOnlyList<CalibrationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CalibrationDto>> Handle(ListCalibrationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CalibrationDto>> HandleCoreAsync(ListCalibrationsQuery request, CancellationToken cancellationToken)
    {
        var instrument = await book.RequireAsync(request.InstrumentId, cancellationToken).ConfigureAwait(false);
        var found = await calibrations.ListAsync(x => x.InstrumentId == instrument.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(x => x.CalibratedOn).ThenByDescending(x => x.Id).Select(mapper.Map<CalibrationDto>)];
    }
}
