// <copyright file="InlCoverage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The gate of occasional work: the INL communication must be sent before the work starts and cover the service.</summary>
/// <param name="notifications">The communications.</param>
public sealed class InlCoverage(IRepository<OccasionalInlNotification> notifications)
{
    /// <summary>Tells whether a service date is covered, without failing (for the compliance alerts).</summary>
    /// <param name="sent">The communications sent for a worker.</param>
    /// <param name="serviceDate">The date of the service.</param>
    /// <returns><see langword="true"/> when one covers it.</returns>
    public static bool IsCovered(IEnumerable<OccasionalInlNotification> sent, DateOnly serviceDate) =>
        sent.Any(n => serviceDate >= n.WorkStartDate && serviceDate <= n.WorkEndDate && SentInTime(n));

    /// <summary>Gets the communication that covers a service, or refuses the payment.</summary>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="serviceDate">The service date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    /// <exception cref="BusinessRuleViolationException">No communication sent in time covers the service.</exception>
    public async Task<OccasionalInlNotification> RequireAsync(Guid recipientId, DateOnly serviceDate, CancellationToken cancellationToken)
    {
        var sent = await notifications.ListAsync(n => n.RecipientProfileId == recipientId && n.Status == InlNotificationStatuses.Sent, cancellationToken).ConfigureAwait(false);
        if (sent.Count == 0)
        {
            throw WithholdingRecipientErrors.InlMissing();
        }

        var inPeriod = sent.Where(n => serviceDate >= n.WorkStartDate && serviceDate <= n.WorkEndDate).OrderByDescending(n => n.WorkStartDate).ToList();
        var covering = inPeriod.Find(SentInTime);
        return covering ?? throw (inPeriod.Count > 0 ? WithholdingRecipientErrors.InlLate() : WithholdingRecipientErrors.InlExpired());
    }

    private static bool SentInTime(OccasionalInlNotification notification) =>
        notification.SentAt is { } at && DateOnly.FromDateTime(at) <= notification.WorkStartDate;
}
