// <copyright file="GetCustomsCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="GetCustomsCertificateQuery"/>.</summary>
/// <param name="store">The certificates.</param>
public sealed class GetCustomsCertificateQueryHandler(CustomsCertificateStore store)
    : IRequestHandler<GetCustomsCertificateQuery, CustomsCertificateDto>
{
    /// <inheritdoc/>
    public Task<CustomsCertificateDto> Handle(GetCustomsCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsCertificateDto> HandleCoreAsync(GetCustomsCertificateQuery request, CancellationToken cancellationToken)
    {
        var certificate = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesAsync(certificate.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(certificate, lines);
    }
}
