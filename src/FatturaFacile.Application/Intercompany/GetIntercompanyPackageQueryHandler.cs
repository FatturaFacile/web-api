// <copyright file="GetIntercompanyPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyPackageQuery"/>.
/// </summary>
/// <param name="access">The package access.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetIntercompanyPackageQueryHandler(
    IntercompanyPackageAccess access,
    IntercompanyPackages presenter)
    : IRequestHandler<GetIntercompanyPackageQuery, IntercompanyPackageDto>
{
    /// <inheritdoc />
    public Task<IntercompanyPackageDto> Handle(GetIntercompanyPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyPackageDto> HandleCoreAsync(GetIntercompanyPackageQuery request, CancellationToken cancellationToken)
    {
        var package = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return presenter.Present(package, withPayload: true);
    }
}
