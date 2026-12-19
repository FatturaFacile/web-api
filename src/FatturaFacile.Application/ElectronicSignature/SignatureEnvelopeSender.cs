// <copyright file="SignatureEnvelopeSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Sends a draft envelope: opens it at the engine and gives the link to the first recipients.</summary>
/// <param name="envelopes">The envelopes.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="clock">The clock.</param>
public sealed class SignatureEnvelopeSender(IRepository<SignatureEnvelope> envelopes, SignatureAuditTrail audit, SigningEngine engine, TimeProvider clock)
{
    /// <summary>Sends a draft envelope; the caller saves.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="actor">Who sends it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The envelope is not a draft.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The expiry is in the past.</exception>
    public Task SendAsync(SignatureEnvelope envelope, SignatureAuditActor actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(actor);
        return SendCoreAsync(envelope, actor, cancellationToken);
    }

    private async Task SendCoreAsync(SignatureEnvelope envelope, SignatureAuditActor actor, CancellationToken cancellationToken)
    {
        if (!string.Equals(envelope.Status, SignatureEnvelopeStatuses.Draft, StringComparison.Ordinal))
        {
            throw SignatureErrors.EnvelopeNotDraft();
        }

        var now = clock.GetUtcNow().UtcDateTime;
        if (envelope.ExpiresAt is not { } expires || expires <= now)
        {
            throw SignatureErrors.ExpiryInPast();
        }

        envelope.Status = SignatureEnvelopeStatuses.Pending;
        envelope.SentAt = now;
        envelope.WorkingPath = envelope.OriginalPath;
        envelopes.Update(envelope);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.EnvelopeSent,
            actor,
            recipientId: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["external_id"] = null },
            envelope.OriginalSha256,
            cancellationToken).ConfigureAwait(false);
        await engine.StartRoutingAsync(envelope, cancellationToken).ConfigureAwait(false);
    }
}
