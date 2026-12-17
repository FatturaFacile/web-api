// <copyright file="UpdateRoutingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Changes a routing; the item and the revision label never change.</summary>
/// <param name="routings">The routings.</param>
/// <param name="items">The items.</param>
/// <param name="writer">The writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRoutingCommandHandler(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingItem> items,
    RoutingWriter writer,
    RoutingReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateRoutingCommand, RoutingDto>
{
    /// <inheritdoc/>
    public Task<RoutingDto> Handle(UpdateRoutingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoutingDto> HandleCoreAsync(UpdateRoutingCommand request, CancellationToken cancellationToken)
    {
        var routing = await routings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.RoutingNotFound();
        var previousBom = routing.BomId;
        routing.Name = request.Name.Value ?? routing.Name;
        routing.Status = request.Status.Value ?? routing.Status;
        routing.EffectiveFrom = request.EffectiveFrom.Or(routing.EffectiveFrom);
        routing.EffectiveTo = request.EffectiveTo.Or(routing.EffectiveTo);
        routing.Notes = request.Notes.Or(routing.Notes);
        routing.BomId = request.BomId.Or(routing.BomId);
        if (routing.EffectiveTo < routing.EffectiveFrom)
        {
            throw MasterDataErrors.RoutingPeriod();
        }

        if (request.IsDefault.Value == true)
        {
            var item = await items.GetByIdAsync(routing.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
            await writer.MakeDefaultAsync(routing, item, cancellationToken).ConfigureAwait(false);
            items.Update(item);
        }

        routings.Update(routing);
        if (request.Operations.Value is { } lines)
        {
            await writer.RemoveOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false);
            await writer.AddOperationsAsync(routing, lines, cancellationToken).ConfigureAwait(false);
        }
        else if (routing.BomId != previousBom)
        {
            // The consumed lines belonged to the previous bill of materials.
            await writer.RemoveLinksAsync(routing.Id, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(routing, cancellationToken).ConfigureAwait(false);
    }
}
