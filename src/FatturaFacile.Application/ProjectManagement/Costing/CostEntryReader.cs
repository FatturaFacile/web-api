// <copyright file="CostEntryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Describes a cost entry with its allocations.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CostEntryReader(IRepository<PrjCostAllocation> allocations, IMapper mapper)
{
    /// <summary>Describes the entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<CostEntryDto> DescribeAsync(PrjCostEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return DescribeCoreAsync(entry, cancellationToken);
    }

    private async Task<CostEntryDto> DescribeCoreAsync(PrjCostEntry entry, CancellationToken cancellationToken)
    {
        var shares = await allocations.ListAsync(a => a.CostEntryId == entry.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CostEntryDto>(entry) with { Allocations = mapper.Map<List<CostAllocationDto>>(shares) };
    }
}
