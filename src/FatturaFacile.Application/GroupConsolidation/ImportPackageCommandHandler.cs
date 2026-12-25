// <copyright file="ImportPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ImportPackageCommand"/>.</summary>
/// <param name="nodeViews">The nodeViews.</param>
/// <param name="views">The views.</param>
/// <param name="packages">The packages.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ImportPackageCommandHandler(OwnershipNodeViews nodeViews, PerimeterViews views, GroupPackageStore packages, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportPackageCommand, PackageDto>
{
    /// <inheritdoc/>
    public Task<PackageDto> Handle(ImportPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackageDto> HandleCoreAsync(ImportPackageCommand request, CancellationToken cancellationToken)
    {
        var node = await nodeViews.RequireAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        var perimeter = await views.RequireOpenAsync(node.PerimeterId, cancellationToken).ConfigureAwait(false);
        var content = GroupPackageParser.Parse(request.FileName, request.Content);
        var view = await packages.StoreAsync(perimeter, node, content, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return view;
    }
}
