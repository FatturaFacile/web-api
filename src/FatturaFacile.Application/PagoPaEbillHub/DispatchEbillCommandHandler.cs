// <copyright file="DispatchEbillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="DispatchEbillCommand"/>.</summary>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="reader">The reader.</param>
public sealed class DispatchEbillCommandHandler(EbillHubDispatcher dispatcher, EbillHubTransmissionReader reader)
    : IRequestHandler<DispatchEbillCommand, EbillHubTransmissionDto>
{
    /// <inheritdoc/>
    public Task<EbillHubTransmissionDto> Handle(DispatchEbillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillHubTransmissionDto> HandleCoreAsync(DispatchEbillCommand request, CancellationToken cancellationToken)
    {
        var transmission = await dispatcher.DispatchAsync(request.InvoiceId!.Value, request.BillerProfileId, request.ForceFallback, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(transmission, withEvents: true, cancellationToken).ConfigureAwait(false);
    }
}
