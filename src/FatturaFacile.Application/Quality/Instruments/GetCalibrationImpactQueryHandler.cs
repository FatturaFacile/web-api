// <copyright file="GetCalibrationImpactQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="GetCalibrationImpactQuery"/>.</summary>
/// <param name="calibrations">The calibrations.</param>
/// <param name="samples">The samples.</param>
/// <param name="characteristics">The characteristics.</param>
public sealed class GetCalibrationImpactQueryHandler(IRepository<QualityCalibration> calibrations, IRepository<QualitySpcSample> samples, IRepository<QualitySpcCharacteristic> characteristics) : IRequestHandler<GetCalibrationImpactQuery, CalibrationImpactDto>
{
    /// <inheritdoc/>
    public Task<CalibrationImpactDto> Handle(GetCalibrationImpactQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CalibrationImpactDto> HandleCoreAsync(GetCalibrationImpactQuery request, CancellationToken cancellationToken)
    {
        var calibration = await calibrations.GetByIdAsync(request.CalibrationId, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.CalibrationNotFound();
        var history = await calibrations.ListAsync(x => x.InstrumentId == calibration.InstrumentId && x.CalibratedOn < calibration.CalibratedOn, cancellationToken).ConfigureAwait(false);
        DateOnly? previous = history.Count == 0 ? null : history.Max(x => x.CalibratedOn);
        var from = previous is { } day ? day.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) : DateTime.MinValue;
        var until = calibration.CalibratedOn.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var found = await samples.ListAsync(x => x.InstrumentId == calibration.InstrumentId && x.SampledAt >= from && x.SampledAt < until, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(x => x.CharacteristicId).Distinct().ToList();
        var names = (await characteristics.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);

        var groups = found.OrderBy(x => x.SampledAt).GroupBy(x => x.CharacteristicId);
        var affected = groups.Select(group =>
        {
            var named = names.GetValueOrDefault(group.Key);
            IReadOnlyList<string> lots = [.. group.Select(x => x.Lot).OfType<string>().Distinct(StringComparer.Ordinal)];
            return new CalibrationImpactCharacteristicDto { CharacteristicId = group.Key, Code = named?.Code, Name = named?.Name, SampleCount = group.Count(), Lots = lots };
        });

        return new CalibrationImpactDto { From = previous, To = calibration.CalibratedOn, SampleCount = found.Count, Characteristics = [.. affected] };
    }
}
