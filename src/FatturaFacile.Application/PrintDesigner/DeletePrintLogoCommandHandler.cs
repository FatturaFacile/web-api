// <copyright file="DeletePrintLogoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="DeletePrintLogoCommand"/>.</summary>
/// <param name="assets">The file store of the pictures.</param>
/// <param name="profiles">The letterhead profiles.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class DeletePrintLogoCommandHandler(IPrintAssetStore assets, IRepository<TenantLetterheadProfile> profiles, ITenantProvider tenantProvider)
    : IRequestHandler<DeletePrintLogoCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePrintLogoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePrintLogoCommand request, CancellationToken cancellationToken)
    {
        if (!PrintLogoRules.IsStoredName(request.Name) || tenantProvider.TenantId is not { } tenantId)
        {
            throw PrintDesignerErrors.LogoNotFound();
        }

        var path = PrintLogoRules.PathOf(request.Name);
        var rows = await profiles.ListAsync(profile => profile.LogoAssetPath == path || profile.SecondaryLogoPath == path, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            throw PrintDesignerErrors.LogoInUse();
        }

        var deleted = await assets.DeleteAsync(tenantId, path, cancellationToken).ConfigureAwait(false);
        return deleted ? Unit.Value : throw PrintDesignerErrors.LogoNotFound();
    }
}
