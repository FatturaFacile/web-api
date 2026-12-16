// <copyright file="ListIndustrialCostCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Handles <see cref="ListIndustrialCostCentersQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListIndustrialCostCentersQueryHandler(IRepository<IndustrialCostCenter> centers, IMapper mapper)
    : IRequestHandler<ListIndustrialCostCentersQuery, IReadOnlyList<IndustrialCostCenterDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<IndustrialCostCenterDto>> Handle(ListIndustrialCostCentersQuery request, CancellationToken cancellationToken)
    {
        var rows = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.AllocationOrder).ThenBy(c => c.Code, StringComparer.Ordinal).Select(mapper.Map<IndustrialCostCenterDto>)];
    }
}
