// <copyright file="DownloadIntercompanyPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="DownloadIntercompanyPackageQuery"/>.
/// </summary>
/// <param name="access">The package access.</param>
public sealed class DownloadIntercompanyPackageQueryHandler(
    IntercompanyPackageAccess access)
    : IRequestHandler<DownloadIntercompanyPackageQuery, IntercompanyFileDto>
{
    /// <inheritdoc />
    public Task<IntercompanyFileDto> Handle(DownloadIntercompanyPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyFileDto> HandleCoreAsync(DownloadIntercompanyPackageQuery request, CancellationToken cancellationToken)
    {
        var package = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return IntercompanyPackageRenderer.Render(package, request.Format);
    }
}
