// <copyright file="ArubaTransmissionRefresher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the state of an invoice at Aruba.</summary>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaTransmissionRefresher(IArubaGateway gateway, IDateTimeProvider clock)
{
    /// <summary>Aligns an invoice with Aruba; the caller saves. A final state is not replaced by one that is not final.</summary>
    /// <param name="transmission">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoice is updated.</returns>
    public Task RefreshAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return RefreshCoreAsync(transmission, cancellationToken);
    }

    private async Task RefreshCoreAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        if (transmission.ArubaId is not { } arubaId
            || await gateway.GetInvoiceStateAsync(arubaId, transmission.Direction, cancellationToken).ConfigureAwait(false) is not { } state)
        {
            return;
        }

        if (!ArubaInvoiceStatuses.IsFinal(transmission.Status) || ArubaInvoiceStatuses.IsFinal(state.Status))
        {
            transmission.Status = state.Status;
        }

        transmission.StatusCode = state.StatusCode;
        transmission.StatusDescription = state.StatusDescription;
        transmission.SdiId = string.IsNullOrEmpty(state.SdiId) ? transmission.SdiId : state.SdiId;
        transmission.PddAvailable = state.PddAvailable;
        transmission.AsyncErrors = state.AsyncErrors;
        transmission.ArubaUpdatedAt = state.UpdatedAt;
        transmission.LastSyncedAt = clock.UtcNow;
    }
}
