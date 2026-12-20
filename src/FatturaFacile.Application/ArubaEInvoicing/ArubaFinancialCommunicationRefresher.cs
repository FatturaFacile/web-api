// <copyright file="ArubaFinancialCommunicationRefresher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the state of a financial communication at Aruba.</summary>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaFinancialCommunicationRefresher(IArubaGateway gateway, IDateTimeProvider clock)
{
    /// <summary>Updates a communication that is not settled; the caller saves.</summary>
    /// <param name="communication">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the communication is updated.</returns>
    public Task RefreshAsync(ArubaFinancialCommunication communication, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(communication);
        return RefreshCoreAsync(communication, cancellationToken);
    }

    private async Task RefreshCoreAsync(ArubaFinancialCommunication communication, CancellationToken cancellationToken)
    {
        if (ArubaFinancialCommunicationStatuses.IsFinal(communication.Status) || string.IsNullOrEmpty(communication.RequestId))
        {
            return;
        }

        var state = await gateway.GetFinancialCommunicationStateAsync(communication.RequestId, cancellationToken).ConfigureAwait(false);
        communication.Status = state.Status;
        communication.Result = state.Result;
        communication.NotifyResult = state.NotifyResult;
        communication.ElaboratedResult = state.ElaboratedResult;
        communication.ReceiptAt = state.ReceiptAt;
        communication.PddAvailable = state.PddAvailable;
        communication.Error = state.Error;
        communication.LastCheckedAt = clock.UtcNow;
    }
}
