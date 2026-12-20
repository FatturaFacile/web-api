// <copyright file="GetEbillHubTransmissionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="GetEbillHubTransmissionQuery"/>.</summary>
/// <param name="lookup">The transmissions of the hub.</param>
/// <param name="reader">The reader.</param>
public sealed class GetEbillHubTransmissionQueryHandler(EbillHubTransmissionLookup lookup, EbillHubTransmissionReader reader)
    : IRequestHandler<GetEbillHubTransmissionQuery, EbillHubTransmissionDto>
{
    /// <inheritdoc/>
    public Task<EbillHubTransmissionDto> Handle(GetEbillHubTransmissionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillHubTransmissionDto> HandleCoreAsync(GetEbillHubTransmissionQuery request, CancellationToken cancellationToken)
    {
        var transmission = await lookup.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(transmission, withEvents: true, cancellationToken).ConfigureAwait(false);
    }
}
