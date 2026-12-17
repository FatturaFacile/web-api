// <copyright file="CreateRoutingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Creates a routing.</summary>
/// <param name="routings">The routings.</param>
/// <param name="items">The items.</param>
/// <param name="writer">The writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRoutingCommandHandler(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingItem> items,
    RoutingWriter writer,
    RoutingReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRoutingCommand, RoutingDto>
{
    /// <inheritdoc/>
    public Task<RoutingDto> Handle(CreateRoutingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoutingDto> HandleCoreAsync(CreateRoutingCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.MfgItemId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var number = "RTG-" + item.ItemCode.ToUpperInvariant();
        var revision = request.Revision.Value ?? "A";
        if (await routings.AnyAsync(r => r.RoutingNumber == number && r.Revision == revision, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.RoutingRevisionExists(number, revision);
        }

        var routing = new ManufacturingRouting
        {
            RoutingNumber = number,
            ItemId = item.Id,
            Name = request.Name.Value!,
            Revision = revision,
            Status = ManufacturingVocabulary.Active,
            EffectiveFrom = request.EffectiveFrom.Value,
            EffectiveTo = request.EffectiveTo.Value,
            Notes = request.Notes.Value,
            BomId = request.BomId.Value,
        };
        if (request.IsDefault.Value ?? true)
        {
            await writer.MakeDefaultAsync(routing, item, cancellationToken).ConfigureAwait(false);
            items.Update(item);
        }

        await routings.AddAsync(routing, cancellationToken).ConfigureAwait(false);
        await writer.AddOperationsAsync(routing, request.Operations.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(routing, cancellationToken).ConfigureAwait(false);
    }
}
