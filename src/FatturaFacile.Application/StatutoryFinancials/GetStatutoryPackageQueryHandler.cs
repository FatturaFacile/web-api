// <copyright file="GetStatutoryPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GetStatutoryPackageQuery"/>.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="deposits">The deposit packages.</param>
public sealed class GetStatutoryPackageQueryHandler(DossierAccess access, DepositPackages deposits)
    : IRequestHandler<GetStatutoryPackageQuery, PackageBundleDto>
{
    /// <inheritdoc/>
    public Task<PackageBundleDto> Handle(GetStatutoryPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackageBundleDto> HandleCoreAsync(GetStatutoryPackageQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var package = await deposits.FindAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var documents = await deposits.ArtifactsAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        return new PackageBundleDto(DepositPackages.View(dossier, package), documents);
    }
}
