// <copyright file="ListOrderVariancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="ListOrderVariancesQuery"/>.</summary>
/// <param name="variances">The variances.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOrderVariancesQueryHandler(IRepository<ProductionCostVarianceBreakdown> variances, IMapper mapper)
    : IRequestHandler<ListOrderVariancesQuery, IReadOnlyList<VarianceBreakdownDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<VarianceBreakdownDto>> Handle(ListOrderVariancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<VarianceBreakdownDto>> HandleCoreAsync(ListOrderVariancesQuery request, CancellationToken cancellationToken)
    {
        var found = await variances.ListAsync(v => v.ProductionOrderId == request.OrderId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(v => string.Equals(v.Scope, LedgerContract.OrderScope, StringComparison.Ordinal) ? 0 : 1).ThenBy(v => v.LineReference, StringComparer.Ordinal).Select(mapper.Map<VarianceBreakdownDto>)];
    }
}
