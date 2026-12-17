// <copyright file="GetWorkCenterHierarchyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Builds the tree of a work center.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="machines">The machines.</param>
public sealed class GetWorkCenterHierarchyQueryHandler(IRepository<ManufacturingWorkCenter> centers, IRepository<ManufacturingMachine> machines)
    : IRequestHandler<GetWorkCenterHierarchyQuery, WorkCenterNodeDto>
{
    private const int MaxDepth = 20;

    /// <inheritdoc/>
    public Task<WorkCenterNodeDto> Handle(GetWorkCenterHierarchyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static WorkCenterNodeDto Node(ManufacturingWorkCenter center, ILookup<Guid?, ManufacturingWorkCenter> children, ILookup<Guid, WorkCenterMachineDto> equipment, int depth)
    {
        IReadOnlyList<WorkCenterNodeDto> nodes = depth >= MaxDepth
            ? []
            : [.. children[center.Id].OrderBy(c => c.WorkCenterCode, StringComparer.Ordinal).Select(c => Node(c, children, equipment, depth + 1))];

        return new(center.Id, center.WorkCenterCode, center.Name, center.Status, [.. equipment[center.Id]], nodes);
    }

    private async Task<WorkCenterNodeDto> HandleCoreAsync(GetWorkCenterHierarchyQuery request, CancellationToken cancellationToken)
    {
        var root = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var nested = await centers.ListAsync(c => c.ParentWorkCenterId != null, cancellationToken).ConfigureAwait(false);
        var equipment = (await machines.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .OrderBy(m => m.MachineCode, StringComparer.Ordinal)
            .ToLookup(m => m.WorkCenterId, m => new WorkCenterMachineDto(m.Id, m.MachineCode, m.Name, m.Status));
        return Node(root, nested.ToLookup(c => c.ParentWorkCenterId), equipment, 0);
    }
}
