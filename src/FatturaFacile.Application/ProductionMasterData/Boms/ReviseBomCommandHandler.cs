// <copyright file="ReviseBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Copies a revision into a new draft, applying the line changes.</summary>
/// <param name="boms">The boms.</param>
/// <param name="exploder">The exploder.</param>
/// <param name="writer">The writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ReviseBomCommandHandler(IRepository<BillOfMaterials> boms, BomExploder exploder, BomWriter writer, BomReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ReviseBomCommand, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(ReviseBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(ReviseBomCommand request, CancellationToken cancellationToken)
    {
        var source = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        if (source.IsLocked)
        {
            throw MasterDataErrors.BomLocked();
        }

        var revision = request.NewRevision.Value ?? BomRevisionLabel.After(source.Revision, source.Version);
        if (await boms.AnyAsync(b => b.BomNumber == source.BomNumber && b.Revision == revision, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.BomRevisionExists("new_revision", source.BomNumber, revision);
        }

        var current = await exploder.ListLinesAsync(source.Id, cancellationToken).ConfigureAwait(false);
        var lines = BomLineChanges.Apply(current, request.Components.Value ?? []);
        var draft = new BillOfMaterials
        {
            BomNumber = source.BomNumber,
            ItemId = source.ItemId,
            Name = source.Name,
            Revision = revision,
            Version = await writer.NextVersionAsync(source.BomNumber, cancellationToken).ConfigureAwait(false),
            BomType = source.BomType,
            BaseQuantity = source.BaseQuantity,
            Uom = source.Uom,
            EffectiveFrom = request.EffectiveFrom.Value,
            SupersedesBomId = source.Id,
            Notes = $"Revision {revision} of {source.Revision}: {request.Reason.Value}",
        };
        await boms.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        await writer.AddLinesAsync(draft, lines, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(draft, cancellationToken).ConfigureAwait(false);
    }
}
