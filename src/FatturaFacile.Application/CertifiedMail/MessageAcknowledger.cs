// <copyright file="MessageAcknowledger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Takes charge of a message, which stops the escalation; the caller saves the changes.</summary>
/// <param name="deadlines">The deadlines.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class MessageAcknowledger(IRepository<LegalDeadline> deadlines, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>Records who took charge and when; a message already taken is left alone.</summary>
    /// <param name="message">The tracked message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task telling whether something changed.</returns>
    public Task<bool> AcknowledgeAsync(CertifiedMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return AcknowledgeCoreAsync(message, cancellationToken);
    }

    private async Task<bool> AcknowledgeCoreAsync(CertifiedMessage message, CancellationToken cancellationToken)
    {
        if (message.AcknowledgedAt is not null)
        {
            return false;
        }

        var now = clock.UtcNow;
        message.AcknowledgedAt = now;
        message.AcknowledgedBy = currentUser.UserId;
        message.TakenChargeAt = now;
        message.AssignedUserId ??= currentUser.UserId;
        if (CertifiedMailVocabulary.OpenTriage.Contains(message.TriageStatus, StringComparer.Ordinal))
        {
            message.TriageStatus = CertifiedMailVocabulary.InProgress;
        }

        var open = await deadlines.ListAsync(
            d => d.MessageId == message.Id && d.Status == CertifiedMailVocabulary.DeadlineOpen && d.AcknowledgedAt == null,
            cancellationToken).ConfigureAwait(false);
        foreach (var deadline in open)
        {
            deadline.AcknowledgedAt = now;
            deadline.AcknowledgedBy = currentUser.UserId;
            deadlines.Update(deadline);
        }

        return true;
    }
}
