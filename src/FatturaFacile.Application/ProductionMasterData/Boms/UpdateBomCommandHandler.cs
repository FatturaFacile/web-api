// <copyright file="UpdateBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Changes a draft revision.</summary>
/// <param name="boms">The boms.</param>
/// <param name="components">The components.</param>
/// <param name="writer">The writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class UpdateBomCommandHandler(IRepository<BillOfMaterials> boms, IRepository<BillOfMaterialsComponent> components, BomWriter writer, BomReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBomCommand, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(UpdateBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(UpdateBomCommand request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        if (bom.IsLocked)
        {
            throw MasterDataErrors.BomLocked();
        }

        if (!string.Equals(bom.Status, ManufacturingVocabulary.Draft, StringComparison.Ordinal))
        {
            throw MasterDataErrors.BomNotDraft(bom.BomNumber, bom.Revision);
        }

        bom.Name = request.Name.Or(bom.Name) ?? bom.Name;
        bom.BomType = request.BomType.Or(bom.BomType) ?? bom.BomType;
        bom.BaseQuantity = MasterDataRules.Round(request.BaseQuantity.Or(bom.BaseQuantity) ?? bom.BaseQuantity);
        bom.Uom = request.Uom.Or(bom.Uom) ?? bom.Uom;
        bom.EffectiveFrom = request.EffectiveFrom.Or(bom.EffectiveFrom);
        bom.EffectiveTo = request.EffectiveTo.Or(bom.EffectiveTo);
        bom.Notes = request.Notes.Or(bom.Notes);
        if (request.Components.Value is { } lines)
        {
            foreach (var old in await components.ListAsync(c => c.BomId == bom.Id, cancellationToken).ConfigureAwait(false))
            {
                components.Remove(old);
            }

            await writer.AddLinesAsync(bom, lines, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
    }
}
