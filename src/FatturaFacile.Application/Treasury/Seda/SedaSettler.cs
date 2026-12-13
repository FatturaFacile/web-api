// <copyright file="SedaSettler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Records the answer of the debtor bank to a request.</summary>
/// <param name="messages">The messages.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="log">The mandate log.</param>
/// <param name="clock">The clock.</param>
public sealed class SedaSettler(IRepository<SedaMessage> messages, IRepository<SddMandate> mandates, SddMandateStore log, IDateTimeProvider clock)
{
    /// <summary>Settles a pending request (not saved). An answered request is left as it is.</summary>
    /// <param name="request">The outbound request.</param>
    /// <param name="accepted">Whether the bank accepted it.</param>
    /// <param name="code">The reason code.</param>
    /// <param name="payload">The answer file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the request was pending.</returns>
    public Task<bool> SettleAsync(SedaMessage request, bool accepted, string? code, string? payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SettleCoreAsync(request, accepted, code, payload, cancellationToken);
    }

    private async Task<bool> SettleCoreAsync(SedaMessage request, bool accepted, string? code, string? payload, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Status, SedaMessageStatuses.Pending, StringComparison.Ordinal))
        {
            return false;
        }

        var status = accepted ? SedaMessageStatuses.Accepted : SedaMessageStatuses.Rejected;
        var now = clock.UtcNow;
        request.Status = status;
        request.ResponseCode = code;
        request.ProcessedAt = now;
        messages.Update(request);
        await messages.AddAsync(
            new SedaMessage
            {
                MandateId = request.MandateId,
                Direction = SedaDirections.Inbound,
                MessageType = SedaMessageTypes.Response,
                Status = status,
                Reference = request.Reference,
                ResponseCode = code,
                Payload = payload,
                ProcessedAt = now,
            },
            cancellationToken).ConfigureAwait(false);

        var mandate = await mandates.GetByIdAsync(request.MandateId, cancellationToken).ConfigureAwait(false);
        if (mandate is not null && !string.Equals(request.MessageType, SedaMessageTypes.Cancellation, StringComparison.Ordinal))
        {
            mandate.SedaStatus = accepted ? SddSedaStatuses.Confirmed : SddSedaStatuses.Rejected;
            mandates.Update(mandate);
            await log.LogAsync(mandate, SddMandateEventTypes.SedaResponse, new { reference = request.Reference, accepted, code }, cancellationToken).ConfigureAwait(false);
        }

        return true;
    }
}
