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
        var covering = inPeriod.Find(n => n.SentAt is { } at && DateOnly.FromDateTime(at) <= n.WorkStartDate);
        return covering ?? throw (inPeriod.Count > 0 ? WithholdingRecipientErrors.InlLate() : WithholdingRecipientErrors.InlExpired());
    }
}
