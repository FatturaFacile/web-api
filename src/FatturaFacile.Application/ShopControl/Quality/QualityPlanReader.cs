// <copyright file="QualityPlanReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Describes inspection plans with their characteristics.</summary>
/// <param name="characteristics">The characteristics.</param>
/// <param name="mapper">The mapper.</param>
public sealed class QualityPlanReader(IRepository<ManufacturingQualityCharacteristic> characteristics, IMapper mapper)
{
    /// <summary>Describes a page of plans.</summary>
    /// <param name="plans">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the same order.</returns>
    public async Task<IReadOnlyList<ProductionQualityPlanDto>> DescribeAllAsync(IReadOnlyList<ManufacturingQualityPlan> plans, CancellationToken cancellationToken)
    {
        var ids = plans.Select(p => p.Id).ToList();
        var rows = (await characteristics.ListAsync(c => ids.Contains(c.QualityPlanId), cancellationToken).ConfigureAwait(false)).ToLookup(c => c.QualityPlanId);
        return [.. plans.Select(p => mapper.Map<ProductionQualityPlanDto>(p) with { Characteristics = [.. rows[p.Id].OrderBy(c => c.Position).Select(mapper.Map<ProductionQualityCharacteristicDto>)] })];
    }
}
