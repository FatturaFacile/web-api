// <copyright file="GetScannerProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Handles <see cref="GetScannerProfileQuery"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetScannerProfileQueryHandler(IRepository<ScannerProfile> profiles, ScannerProfileReader reader)
    : IRequestHandler<GetScannerProfileQuery, ScannerProfileDto>
{
    /// <inheritdoc />
    public Task<ScannerProfileDto> Handle(GetScannerProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerProfileDto> HandleCoreAsync(GetScannerProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(request.ScannerProfileId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerProfileNotFound();
        return (await reader.PresentAsync([profile], cancellationToken).ConfigureAwait(false))[0];
    }
}
