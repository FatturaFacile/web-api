// <copyright file="SigningStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The envelopes and the recipients the signing ceremony works on.</summary>
/// <param name="envelopes">The envelopes.</param>
/// <param name="recipients">The recipients.</param>
public sealed class SigningStore(IRepository<SignatureEnvelope> envelopes, IRepository<SignatureRecipient> recipients)
{
    /// <summary>Marks an envelope as changed.</summary>
    /// <param name="envelope">The envelope.</param>
    public void Update(SignatureEnvelope envelope) => envelopes.Update(envelope);

    /// <summary>Marks a recipient as changed.</summary>
    /// <param name="recipient">The recipient.</param>
    public void Update(SignatureRecipient recipient) => recipients.Update(recipient);

    /// <summary>Lists every recipient of an envelope, in the order they sign, with the changes not saved yet.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipients.</returns>
    public async Task<IReadOnlyList<SignatureRecipient>> RecipientsAsync(Guid envelopeId, CancellationToken cancellationToken)
    {
        var rows = await recipients.ListAsync(r => r.EnvelopeId == envelopeId, cancellationToken).ConfigureAwait(false);

        // The list is untracked and shows the stored values; reading by identifier returns the instance that carries the pending ones
        var current = new List<SignatureRecipient>(rows.Count);
        foreach (var row in rows)
        {
            current.Add(await recipients.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? row);
        }

        return [.. current.OrderBy(r => r.SigningOrder).ThenBy(r => r.Id)];
    }

    /// <summary>Lists the recipients who have to act (everybody but the copy recipients), in the order they sign.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipients.</returns>
    public async Task<IReadOnlyList<SignatureRecipient>> ActingAsync(Guid envelopeId, CancellationToken cancellationToken)
    {
        var rows = await RecipientsAsync(envelopeId, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(r => SignatureRecipientRoles.Acts(r.Role))];
    }

    /// <summary>Cancels the recipients who have neither signed nor declined, because the envelope ended.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CancelOpenAsync(Guid envelopeId, CancellationToken cancellationToken)
    {
        foreach (var recipient in await RecipientsAsync(envelopeId, cancellationToken).ConfigureAwait(false))
        {
            if (!string.Equals(recipient.Status, SignatureRecipientStatuses.HasSigned, StringComparison.Ordinal)
                && !string.Equals(recipient.Status, SignatureRecipientStatuses.Declined, StringComparison.Ordinal))
            {
                recipient.Status = SignatureRecipientStatuses.Cancelled;
                recipients.Update(recipient);
            }
        }
    }
}
