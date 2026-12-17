// <copyright file="SpcSampleBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Reads and describes the SPC samples.</summary>
/// <param name="samples">The samples.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SpcSampleBook(IRepository<QualitySpcSample> samples, IMapper mapper)
{
    /// <summary>Describes a sample.</summary>
    /// <param name="sample">The sample.</param>
    /// <returns>The description.</returns>
    public SpcSampleDto Describe(QualitySpcSample sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        return mapper.Map<SpcSampleDto>(sample) with { Measurements = Parse(sample.Measurements) };
    }

    /// <summary>Builds the control chart over the latest subgroups.</summary>
    /// <param name="characteristic">The characteristic.</param>
    /// <param name="limit">The number of latest subgroups to use.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chart.</returns>
    public Task<SpcChartDto> ChartAsync(QualitySpcCharacteristic characteristic, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(characteristic);
        return ChartCoreAsync(characteristic, limit, cancellationToken);
    }

    private static decimal[] Parse(string measurements) => JsonSerializer.Deserialize<decimal[]>(measurements) ?? [];

    private async Task<SpcChartDto> ChartCoreAsync(QualitySpcCharacteristic characteristic, int limit, CancellationToken cancellationToken)
    {
        var found = await samples.ListAsync(x => x.CharacteristicId == characteristic.Id, cancellationToken).ConfigureAwait(false);
        List<SpcSubgroup> subgroups =
        [
            .. found.OrderByDescending(x => x.SampledAt).ThenByDescending(x => x.Id)
                .Take(limit)
                .Reverse()
                .Select(x => new SpcSubgroup(x.Id, x.SampledAt, x.Lot, x.Mean, x.Range, Parse(x.Measurements))),
        ];
        return SpcControlChart.Build(characteristic.Id, characteristic.SubgroupSize, characteristic.LowerSpecLimit, characteristic.UpperSpecLimit, subgroups);
    }
}
