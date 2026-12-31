// <copyright file="ExtractPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ExtractPackageCommand"/>.</summary>
/// <param name="nodeViews">The nodeViews.</param>
/// <param name="views">The views.</param>
/// <param name="extractor">The extractor.</param>
/// <param name="packages">The packages.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ExtractPackageCommandHandler(OwnershipNodeViews nodeViews, PerimeterViews views, GroupPackageExtractor extractor, GroupPackageStore packages, IUnitOfWork unitOfWork)
    : IRequestHandler<ExtractPackageCommand, PackageDto>
{
    /// <inheritdoc/>
    public Task<PackageDto> Handle(ExtractPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackageDto> HandleCoreAsync(ExtractPackageCommand request, CancellationToken cancellationToken)
    {
        var node = await nodeViews.RequireAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        var perimeter = await views.RequireOpenAsync(node.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = await extractor.ExtractAsync(perimeter, node, cancellationToken).ConfigureAwait(false);
        var view = await packages.StoreAsync(perimeter, node, new GroupPackageContent("internal", FileName: null, rows), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return view;
    }
}
