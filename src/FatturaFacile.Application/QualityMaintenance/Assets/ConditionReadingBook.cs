// <copyright file="ConditionReadingBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Describes condition readings with their rule.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConditionReadingBook(IRepository<QmcConditionRule> rules, IMapper mapper)
{
    /// <summary>Describes readings.</summary>
    /// <param name="readings">The readings.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the order given.</returns>
    public Task<IReadOnlyList<ConditionReadingDto>> DescribeAsync(IReadOnlyList<QmcConditionReading> readings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(readings);
        return DescribeCoreAsync(readings, cancellationToken);
    }

    private async Task<IReadOnlyList<ConditionReadingDto>> DescribeCoreAsync(IReadOnlyList<QmcConditionReading> readings, CancellationToken cancellationToken)
    {
        var ids = readings.Select(x => x.RuleId).Distinct().ToList();
        var byId = (await rules.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var described = readings.Select(x =>
        {
            var rule = byId.GetValueOrDefault(x.RuleId);
            return mapper.Map<ConditionReadingDto>(x) with { RuleName = rule?.Name, ParameterCode = rule?.ParameterCode, Unit = rule?.Unit };
        });
        return [.. described];
    }
}
