// <copyright file="FallbackEbillTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Handles <see cref="FallbackEbillTransmissionCommand"/>. A transmission whose debtor approved or paid is refused; one that already
/// went through the fallback channel is returned as it is.
/// </summary>
/// <param name="lookup">The transmissions of the hub.</param>
/// <param name="store">The biller profiles.</param>
/// <param name="fallback">The fallback channel.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FallbackEbillTransmissionCommandHandler(
    EbillHubTransmissionLookup lookup,
    EbillBillerStore store,
    EbillHubFallback fallback,
    EbillHubTransmissionReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<FallbackEbillTransmissionCommand, EbillHubTransmissionDto>
{
    private static readonly string[] Settled = [EbillTransmissionStatuses.ApprovedByDebtor, EbillTransmissionStatuses.PaidReconciled];

    /// <inheritdoc/>
    public Task<EbillHubTransmissionDto> Handle(FallbackEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillHubTransmissionDto> HandleCoreAsync(FallbackEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        var transmission = await lookup.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (transmission.FallbackExecutedAt is null)
        {
            if (Settled.Contains(transmission.Status, StringComparer.Ordinal))
            {
                throw HubErrors.FallbackNotAllowed();
            }

            var profile = await store.RequireAsync(transmission.BillerProfileId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
            await fallback.ExecuteAsync(transmission, profile, EbillHubFallback.Requested, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await reader.PresentAsync(transmission, withEvents: true, cancellationToken).ConfigureAwait(false);
    }
}
