// <copyright file="SubcontractReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Describes subcontract orders with their components.</summary>
/// <param name="lines">The components.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SubcontractReader(IRepository<ManufacturingSubcontractLine> lines, IMapper mapper)
{
    /// <summary>Describes one order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<SubcontractOrderDto> DescribeAsync(ManufacturingSubcontractOrder order, CancellationToken cancellationToken) =>
        (await DescribeAllAsync([order], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes a page of orders.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the same order.</returns>
    public async Task<IReadOnlyList<SubcontractOrderDto>> DescribeAllAsync(IReadOnlyList<ManufacturingSubcontractOrder> orders, CancellationToken cancellationToken)
    {
        var ids = orders.Select(o => o.Id).ToList();
        var rows = (await lines.ListAsync(l => ids.Contains(l.SubcontractOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.SubcontractOrderId);
        return [.. orders.Select(o => mapper.Map<SubcontractOrderDto>(o) with { Lines = [.. rows[o.Id].OrderBy(l => l.Id).Select(mapper.Map<SubcontractLineDto>)] })];
    }
}
