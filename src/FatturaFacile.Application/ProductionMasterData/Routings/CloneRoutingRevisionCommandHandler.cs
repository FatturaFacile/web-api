// <copyright file="CloneRoutingRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Copies a routing with its operations and links into a draft revision.</summary>
/// <param name="routings">The routings.</param>
/// <param name="operations">The operations.</param>
/// <param name="links">The consumed lines.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloneRoutingRevisionCommandHandler(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingOperation> operations,
    IRepository<ManufacturingRoutingStepComponent> links,
    RoutingReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CloneRoutingRevisionCommand, RoutingDto>
{
    /// <inheritdoc/>
    public Task<RoutingDto> Handle(CloneRoutingRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ManufacturingOperation Copy(ManufacturingOperation source, Guid routingId) => new()
    {
        RoutingId = routingId,
        Sequence = source.Sequence,
        OperationCode = source.OperationCode,
        Name = source.Name,
        Description = source.Description,
        WorkCenterId = source.WorkCenterId,
        MachineCenterId = source.MachineCenterId,
        OperationType = source.OperationType,
        SetupTimeMinutes = source.SetupTimeMinutes,
        RunTimeMinutesPerUnit = source.RunTimeMinutesPerUnit,
        LaborTimeMinutesPerUnit = source.LaborTimeMinutesPerUnit,
        QueueTimeMinutes = source.QueueTimeMinutes,
        WaitTimeMinutes = source.WaitTimeMinutes,
        TeardownTimeMinutes = source.TeardownTimeMinutes,
        PostOperationWaitMinutes = source.PostOperationWaitMinutes,
        MoveTimeMinutes = source.MoveTimeMinutes,
        OverlapTransferBatchQty = source.OverlapTransferBatchQty,
        RequiredOperators = source.RequiredOperators,
        AlternateWorkCenterIds = [.. source.AlternateWorkCenterIds],
        SubcontractorContactId = source.SubcontractorContactId,
        SubcontractUnitCost = source.SubcontractUnitCost,
    };

    private async Task<RoutingDto> HandleCoreAsync(CloneRoutingRevisionCommand request, CancellationToken cancellationToken)
    {
        var source = await routings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.RoutingNotFound();
        var revision = string.IsNullOrWhiteSpace(request.Revision) ? RoutingRevisionLabel.After(source.Revision) : request.Revision.Trim();
        var number = source.RoutingNumber;
        if (await routings.AnyAsync(r => r.RoutingNumber == number && r.Revision == revision, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.RoutingRevisionExists(number, revision);
        }

        var copy = new ManufacturingRouting
        {
            RoutingNumber = number,
            ItemId = source.ItemId,
            Name = source.Name,
            Revision = revision,
            EffectiveFrom = source.EffectiveFrom,
            EffectiveTo = source.EffectiveTo,
            Notes = source.Notes,
            BomId = source.BomId,
        };
        await routings.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        var rows = await reader.ListOperationsAsync(source.Id, cancellationToken).ConfigureAwait(false);
        var consumed = (await reader.ListLinksAsync([.. rows.Select(o => o.Id)], cancellationToken).ConfigureAwait(false)).ToLookup(l => l.OperationId);
        foreach (var row in rows)
        {
            var operation = Copy(row, copy.Id);
            await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);
            foreach (var link in consumed[row.Id])
            {
                await links.AddAsync(
                    new ManufacturingRoutingStepComponent
                    {
                        OperationId = operation.Id,
                        BomComponentId = link.BomComponentId,
                        BackflushOnCompletion = link.BackflushOnCompletion,
                        Notes = link.Notes,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(copy, cancellationToken).ConfigureAwait(false);
    }
}
