// <copyright file="AttachCustomsConsolidationDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Sdi.Common;
using MediatR;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>
/// Handles <see cref="AttachCustomsConsolidationDossierCommand"/>. Neither the target nor the consolidation the dossier
/// leaves may be shared out: a booked freight share does not move to another groupage.
/// </summary>
/// <param name="consolidations">The consolidations.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="tenantLock">The lock that keeps attachment and sharing apart.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class AttachCustomsConsolidationDossierCommandHandler(
    CustomsConsolidationStore consolidations,
    CustomsDossierStore dossiers,
    ISdiProgressiveSequence tenantLock,
    ITenantProvider tenantProvider)
    : IRequestHandler<AttachCustomsConsolidationDossierCommand, CustomsDossierDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierDto> Handle(AttachCustomsConsolidationDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDossierDto> HandleCoreAsync(AttachCustomsConsolidationDossierCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var target = await consolidations.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var dossier = await dossiers.RequireAsync(request.DossierId, cancellationToken).ConfigureAwait(false);
        CustomsConsolidationStore.EnsureOpen(target);
        if (dossier.ConsolidationId is { } current && current != target.Id)
        {
            CustomsConsolidationStore.EnsureOpen(await consolidations.RequireAsync(current, cancellationToken).ConfigureAwait(false));
        }

        dossier.ConsolidationId = target.Id;
        return dossiers.Present(dossier);
    }
}
