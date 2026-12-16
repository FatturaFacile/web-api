// <copyright file="CreateBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Creates a draft revision.</summary>
/// <param name="boms">The boms.</param>
/// <param name="items">The items.</param>
/// <param name="writer">The writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class CreateBomCommandHandler(IRepository<BillOfMaterials> boms, IRepository<ManufacturingItem> items, BomWriter writer, BomReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateBomCommand, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(CreateBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(CreateBomCommand request, CancellationToken cancellationToken)
    {
        var itemId = request.MfgItemId.Value!.Value;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var number = request.BomNumber.Value ?? ("BOM-" + item.ItemCode.ToUpperInvariant());
        var revision = request.Revision.Value ?? "A";
        if (await boms.AnyAsync(b => b.BomNumber == number && b.Revision == revision, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.BomRevisionExists("revision", number, revision);
        }

        var bom = new BillOfMaterials
        {
            BomNumber = number,
            ItemId = item.Id,
            Name = request.Name.Value!,
            Revision = revision,
            Version = await writer.NextVersionAsync(number, cancellationToken).ConfigureAwait(false),
            BomType = request.BomType.Value ?? "standard",
            BaseQuantity = MasterDataRules.Round(request.BaseQuantity.Value ?? 1m),
            Uom = request.Uom.Value ?? item.Uom,
            EffectiveFrom = request.EffectiveFrom.Value,
            EffectiveTo = request.EffectiveTo.Value,
            Notes = request.Notes.Value,
        };
        await boms.AddAsync(bom, cancellationToken).ConfigureAwait(false);
        await writer.AddLinesAsync(bom, request.Components.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
    }
}
