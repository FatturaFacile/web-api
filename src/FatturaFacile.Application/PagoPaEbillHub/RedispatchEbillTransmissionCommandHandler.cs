// <copyright file="RedispatchEbillTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="RedispatchEbillTransmissionCommand"/>: the transmission stays in the history and a new one is sent through the same biller profile.</summary>
/// <param name="lookup">The transmissions of the hub.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="reader">The reader.</param>
public sealed class RedispatchEbillTransmissionCommandHandler(EbillHubTransmissionLookup lookup, EbillHubDispatcher dispatcher, EbillHubTransmissionReader reader)
    : IRequestHandler<RedispatchEbillTransmissionCommand, EbillHubTransmissionDto>
{
    private static readonly string[] Redispatchable =
    [
        EbillTransmissionStatuses.RejectedByDebtor,
        EbillTransmissionStatuses.FailedTechnical,
        EbillTransmissionStatuses.Cancelled,
    ];

    /// <inheritdoc/>
    public Task<EbillHubTransmissionDto> Handle(RedispatchEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillHubTransmissionDto> HandleCoreAsync(RedispatchEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        var transmission = await lookup.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!Redispatchable.Contains(transmission.Status, StringComparer.Ordinal))
        {
            throw HubErrors.RedispatchNotAllowed();
        }

        var created = await dispatcher.DispatchAsync(transmission.InvoiceId, transmission.BillerProfileId, forceFallback: false, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(created, withEvents: true, cancellationToken).ConfigureAwait(false);
    }
}
