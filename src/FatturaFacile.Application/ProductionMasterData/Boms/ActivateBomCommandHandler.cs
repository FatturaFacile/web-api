// <copyright file="ActivateBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Releases a draft revision; the revision effective before ends the day before.</summary>
/// <param name="boms">The boms.</param>
/// <param name="items">The items.</param>
/// <param name="access">The access.</param>
/// <param name="exploder">The exploder.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ActivateBomCommandHandler(IRepository<BillOfMaterials> boms, IRepository<ManufacturingItem> items, ManufacturingApprovalAccess access, BomExploder exploder, BomReader reader, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ActivateBomCommand, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(ActivateBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(ActivateBomCommand request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        if (bom.IsLocked)
        {
            throw MasterDataErrors.BomLocked();
        }

        if (!string.Equals(bom.Status, ManufacturingVocabulary.Draft, StringComparison.Ordinal))
        {
            throw MasterDataErrors.BomNotDraft(bom.BomNumber, bom.Revision);
        }

        var lines = await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            throw MasterDataErrors.BomWithoutComponents();
        }

        var item = await items.GetByIdAsync(bom.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var from = bom.EffectiveFrom ?? today;
        _ = await exploder.ExplodeAsync(bom, 1m, from, cancellationToken).ConfigureAwait(false);
        var others = await boms.ListAsync(
            b => b.ItemId == bom.ItemId && b.Id != bom.Id && (b.Status == ManufacturingVocabulary.Active || b.Status == ManufacturingVocabulary.Superseded),
            cancellationToken).ConfigureAwait(false);
        foreach (var other in others.Where(o => o.EffectiveTo is null || o.EffectiveTo >= from))
        {
            if (other.EffectiveFrom >= from)
            {
                throw MasterDataErrors.BomLaterEffective(other.BomNumber, other.Revision);
            }

            other.EffectiveTo = from.AddDays(-1);
            other.Status = ManufacturingVocabulary.Superseded;
            boms.Update(other);
        }

        bom.Status = ManufacturingVocabulary.Active;
        bom.EffectiveFrom = from;
        bom.ApprovedBy = currentUser.UserId;
        bom.ApprovedAt = clock.UtcNow;
        if (from <= today || item.DefaultBomId is null)
        {
            item.DefaultBomId = bom.Id;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
    }
}
