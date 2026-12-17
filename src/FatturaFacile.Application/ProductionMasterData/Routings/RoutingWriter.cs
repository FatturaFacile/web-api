// <copyright file="RoutingWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Writes the operations of a routing and the default routing of items.</summary>
/// <param name="routings">The routings.</param>
/// <param name="operations">The operations.</param>
/// <param name="links">The consumed lines.</param>
/// <param name="components">The bill of materials lines.</param>
/// <param name="reader">The reader.</param>
public sealed class RoutingWriter(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingOperation> operations,
    IRepository<ManufacturingRoutingStepComponent> links,
    IRepository<BillOfMaterialsComponent> components,
    RoutingReader reader)
{
    /// <summary>Adds the operations: sequences ascend in the submitted order (10, 20, 30 when not given).</summary>
    /// <param name="routing">The routing.</param>
    /// <param name="lines">The operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddOperationsAsync(ManufacturingRouting routing, IReadOnlyList<RoutingOperationInput> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(routing);
        ArgumentNullException.ThrowIfNull(lines);
        return AddOperationsAsyncCoreAsync(routing, lines, cancellationToken);
    }

    /// <summary>Removes the operations and their links.</summary>
    /// <param name="routingId">The routing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveOperationsAsync(Guid routingId, CancellationToken cancellationToken)
    {
        var rows = await reader.ListOperationsAsync(routingId, cancellationToken).ConfigureAwait(false);
        await RemoveLinksAsync(routingId, cancellationToken).ConfigureAwait(false);
        foreach (var operation in rows)
        {
            operations.Remove(operation);
        }
    }

    /// <summary>Removes the consumed lines of the operations.</summary>
    /// <param name="routingId">The routing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveLinksAsync(Guid routingId, CancellationToken cancellationToken)
    {
        var rows = await reader.ListOperationsAsync(routingId, cancellationToken).ConfigureAwait(false);
        foreach (var link in await reader.ListLinksAsync([.. rows.Select(o => o.Id)], cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }
    }

    /// <summary>Makes the routing the only default one of its item.</summary>
    /// <param name="routing">The routing.</param>
    /// <param name="item">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task MakeDefaultAsync(ManufacturingRouting routing, ManufacturingItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(routing);
        ArgumentNullException.ThrowIfNull(item);
        return MakeDefaultAsyncCoreAsync(routing, item, cancellationToken);
    }

    private static ManufacturingOperation Operation(Guid routingId, RoutingOperationInput line, int sequence)
    {
        var subcontractedFallback = line.IsSubcontracted.Value == true ? ManufacturingVocabulary.ExternalSubcontracting : ManufacturingVocabulary.InternalMachining;
        var operation = new ManufacturingOperation
        {
            RoutingId = routingId,
            Sequence = sequence,
            OperationCode = line.OperationCode.Value!,
            Name = line.Name.Value!,
            Description = line.Description.Value,
            WorkCenterId = line.WorkCenterId.Value!.Value,
            MachineCenterId = line.MachineCenterId.Value,
            OperationType = line.OperationType.Value ?? subcontractedFallback,
            SetupTimeMinutes = line.SetupTimeMinutes.Value ?? 0m,
            RunTimeMinutesPerUnit = line.RunTimeMinutesPerUnit.Value ?? 0m,
            LaborTimeMinutesPerUnit = line.LaborTimeMinutesPerUnit.Value ?? 0m,
            QueueTimeMinutes = line.QueueTimeMinutes.Value ?? 0m,
            WaitTimeMinutes = line.WaitTimeMinutes.Value ?? 0m,
            TeardownTimeMinutes = line.TeardownTimeMinutes.Value ?? 0m,
            PostOperationWaitMinutes = line.PostOperationWaitMinutes.Value ?? 0m,
            MoveTimeMinutes = line.MoveTimeMinutes.Value ?? 0m,
            OverlapTransferBatchQty = line.OverlapTransferBatchQty.Value,
            RequiredOperators = line.RequiredOperators.Value ?? 1,
            AlternateWorkCenterIds = [.. (line.AlternateWorkCenterIds.Value ?? []).Select(Guid.Parse)],
            SubcontractorContactId = line.SubcontractorContactId.Value,
            SubcontractUnitCost = MasterDataRules.Round(line.SubcontractUnitCost.Value ?? 0m),
        };
        Validate(operation, line);
        return operation;
    }

    private static void Validate(ManufacturingOperation operation, RoutingOperationInput line)
    {
        if (operation.IsSubcontracted && line.SubcontractUnitCost.Value is null)
        {
            throw MasterDataErrors.RoutingSubcontractCost();
        }

        if (operation.AlternateWorkCenterIds.Contains(operation.WorkCenterId))
        {
            throw MasterDataErrors.WorkCenterAlternate();
        }
    }

    private async Task AddOperationsAsyncCoreAsync(ManufacturingRouting routing, IReadOnlyList<RoutingOperationInput> lines, CancellationToken cancellationToken)
    {
        var bomLines = routing.BomId is { } bomId
            ? (await components.ListAsync(c => c.BomId == bomId, cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToHashSet()
            : null;
        var previous = 0;
        foreach (var line in lines)
        {
            var sequence = line.Sequence.Value ?? (previous == 0 ? 10 : previous + 10);
            if (sequence <= previous)
            {
                throw MasterDataErrors.RoutingSequence(sequence, previous);
            }

            previous = sequence;
            var operation = Operation(routing.Id, line, sequence);
            await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);
            foreach (var link in line.BomComponents.Value ?? [])
            {
                if (bomLines is null)
                {
                    throw MasterDataErrors.RoutingWithoutBom();
                }

                var componentId = link.BomComponentId.Value!.Value;
                if (!bomLines.Contains(componentId))
                {
                    throw MasterDataErrors.RoutingForeignComponent();
                }

                await links.AddAsync(
                    new ManufacturingRoutingStepComponent
                    {
                        OperationId = operation.Id,
                        BomComponentId = componentId,
                        BackflushOnCompletion = link.BackflushOnCompletion.Value ?? true,
                        Notes = link.Notes.Value,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task MakeDefaultAsyncCoreAsync(ManufacturingRouting routing, ManufacturingItem item, CancellationToken cancellationToken)
    {
        var id = routing.Id;
        var itemId = item.Id;
        foreach (var other in await routings.ListAsync(r => r.ItemId == itemId && r.IsDefault && r.Id != id, cancellationToken).ConfigureAwait(false))
        {
            other.IsDefault = false;
            routings.Update(other);
        }

        routing.IsDefault = true;
        item.DefaultRoutingId = id;
    }
}
