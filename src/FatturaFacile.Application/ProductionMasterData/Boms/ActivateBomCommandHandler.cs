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
/// <param name="access">The access.</param>
/// <param name="releaser">The releaser.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ActivateBomCommandHandler(IRepository<BillOfMaterials> boms, ManufacturingApprovalAccess access, BomReleaser releaser, BomReader reader, ICurrentUserService currentUser)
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

        await releaser.ReleaseAsync(bom, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
    }
}
