// <copyright file="ListAllocationDriversQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Handles <see cref="ListAllocationDriversQuery"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAllocationDriversQueryHandler(IRepository<CostAllocationDriver> drivers, IMapper mapper)
    : IRequestHandler<ListAllocationDriversQuery, IReadOnlyList<AllocationDriverDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<AllocationDriverDto>> Handle(ListAllocationDriversQuery request, CancellationToken cancellationToken)
    {
        var rows = await drivers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.Code, StringComparer.Ordinal).Select(mapper.Map<AllocationDriverDto>)];
    }
}
