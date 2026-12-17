// <copyright file="RoutingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Builds the routing representations.</summary>
/// <param name="operations">The operations.</param>
/// <param name="links">The consumed lines.</param>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RoutingReader(
    IRepository<ManufacturingOperation> operations,
    IRepository<ManufacturingRoutingStepComponent> links,
    IRepository<ManufacturingItem> items,
    IMapper mapper)
{
    /// <summary>Lists the operations of a routing in order.</summary>
    /// <param name="routingId">The routing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The operations.</returns>
    public async Task<IReadOnlyList<ManufacturingOperation>> ListOperationsAsync(Guid routingId, CancellationToken cancellationToken)
    {
        var rows = await operations.ListAsync(o => o.RoutingId == routingId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(o => o.Sequence).ThenBy(o => o.Id)];
    }

    /// <summary>Lists the lines consumed by the operations.</summary>
    /// <param name="operationIds">The operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The links.</returns>
    public Task<IReadOnlyList<ManufacturingRoutingStepComponent>> ListLinksAsync(IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operationIds);
        var ids = operationIds.ToList();
        return links.ListAsync(l => ids.Contains(l.OperationId), cancellationToken);
    }

    /// <summary>Describes a routing with its operations.</summary>
    /// <param name="routing">The routing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representation.</returns>
    public async Task<RoutingDto> DescribeAsync(ManufacturingRouting routing, CancellationToken cancellationToken) =>
        (await DescribeAsync([routing], withOperations: true, cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes routings.</summary>
    /// <param name="routings">The routings.</param>
    /// <param name="withOperations">Whether the operations are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representations, in the same order.</returns>
    public Task<IReadOnlyList<RoutingDto>> DescribeAsync(IReadOnlyList<ManufacturingRouting> routings, bool withOperations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(routings);
        return DescribeAsyncCoreAsync(routings, withOperations, cancellationToken);
    }

    private async Task<IReadOnlyList<RoutingDto>> DescribeAsyncCoreAsync(IReadOnlyList<ManufacturingRouting> routings, bool withOperations, CancellationToken cancellationToken)
    {
        var routingIds = routings.Select(r => r.Id).ToList();
        var rows = await operations.ListAsync(o => routingIds.Contains(o.RoutingId), cancellationToken).ConfigureAwait(false);
        var itemIds = routings.Select(r => r.ItemId).Distinct().ToList();
        var found = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var byRouting = rows.OrderBy(o => o.Sequence).ThenBy(o => o.Id).ToLookup(o => o.RoutingId);
        var consumed = withOperations
            ? (await ListLinksAsync([.. rows.Select(o => o.Id)], cancellationToken).ConfigureAwait(false)).ToLookup(l => l.OperationId)
            : null;
        IReadOnlyList<RoutingOperationDto> Describe(Guid routingId, ILookup<Guid, ManufacturingRoutingStepComponent> used) =>
        [
            .. byRouting[routingId].Select(o => mapper.Map<RoutingOperationDto>(o) with
            {
                BomComponents = [.. used[o.Id].OrderBy(l => l.Id).Select(mapper.Map<RoutingStepComponentDto>)],
            }),
        ];

        return
        [
            .. routings.Select(routing => mapper.Map<RoutingDto>(routing) with
            {
                ItemCode = found.GetValueOrDefault(routing.ItemId)?.ItemCode,
                ItemName = found.GetValueOrDefault(routing.ItemId)?.Name,
                OperationsCount = byRouting[routing.Id].Count(),
                Operations = consumed is null ? null : Describe(routing.Id, consumed),
            }),
        ];
    }
}
