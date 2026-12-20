// <copyright file="ArubaEsitoRefresher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the state of an answer of the buyer at Aruba.</summary>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaEsitoRefresher(IArubaGateway gateway, IDateTimeProvider clock)
{
    /// <summary>Updates an answer that is not settled; the caller saves.</summary>
    /// <param name="esito">The answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the answer is updated.</returns>
    public Task RefreshAsync(ArubaEsitoCommittente esito, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(esito);
        return RefreshCoreAsync(esito, cancellationToken);
    }

    private async Task RefreshCoreAsync(ArubaEsitoCommittente esito, CancellationToken cancellationToken)
    {
        if (ArubaEsitoStatuses.IsFinal(esito.Status) || string.IsNullOrEmpty(esito.MessageId))
        {
            return;
        }

        var state = await gateway.GetEsitoStateAsync(esito.MessageId, cancellationToken).ConfigureAwait(false);
        esito.Status = state.Status;
        esito.ErrorCode = state.ErrorCode;
        esito.ErrorDescription = state.ErrorDescription;
        esito.LastCheckedAt = clock.UtcNow;
    }
}
