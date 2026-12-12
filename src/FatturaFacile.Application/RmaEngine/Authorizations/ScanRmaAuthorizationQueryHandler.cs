// <copyright file="ScanRmaAuthorizationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Handles <see cref="ScanRmaAuthorizationQuery"/> (Laravel "RmaController@scan"): the return whose number or tracking number is the
/// scanned code.
/// </summary>
/// <param name="rmas">The returns.</param>
/// <param name="reader">The return reader.</param>
public sealed class ScanRmaAuthorizationQueryHandler(IRepository<RmaAuthorization> rmas, RmaAuthorizationReader reader) : IRequestHandler<ScanRmaAuthorizationQuery, RmaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(ScanRmaAuthorizationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaAuthorizationDto> HandleCoreAsync(ScanRmaAuthorizationQuery request, CancellationToken cancellationToken)
    {
        var code = request.Barcode.Trim();
        var found = (await rmas.ListAsync(r => r.RmaNumber == code || r.TrackingNumber == code, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.RmaNumber, StringComparer.Ordinal)
            .FirstOrDefault() ?? throw RmaEngineErrors.Rma();
        return await reader.ShowAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
