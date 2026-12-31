// <copyright file="GetPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetPackageQuery"/>.</summary>
/// <param name="nodeViews">The nodeViews.</param>
/// <param name="packages">The packages.</param>
public sealed class GetPackageQueryHandler(OwnershipNodeViews nodeViews, GroupPackageStore packages)
    : IRequestHandler<GetPackageQuery, PackageDto?>
{
    /// <inheritdoc/>
    public Task<PackageDto?> Handle(GetPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackageDto?> HandleCoreAsync(GetPackageQuery request, CancellationToken cancellationToken)
    {
        var node = await nodeViews.RequireAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        return await packages.ViewAsync(node.Id, cancellationToken).ConfigureAwait(false);
    }
}
