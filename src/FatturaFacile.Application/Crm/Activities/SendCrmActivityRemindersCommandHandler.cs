// <copyright file="SendCrmActivityRemindersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="SendCrmActivityRemindersCommand"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendCrmActivityRemindersCommandHandler(
    IRepository<CrmActivity> activities,
    CrmLeadNotifier notifier,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendCrmActivityRemindersCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(SendCrmActivityRemindersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<int> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        string[] open = [CrmActivityStatuses.Pending, CrmActivityStatuses.InProgress];
        var due = await activities.ListAsync(
            a => a.ReminderAt <= now && a.ReminderSentAt == null && a.AssignedUserId != null && open.Contains(a.Status),
            cancellationToken).ConfigureAwait(false);
        foreach (var activity in due)
        {
            await notifier.ReminderAsync(activity.AssignedUserId!.Value, activity, cancellationToken).ConfigureAwait(false);
            activity.ReminderSentAt = now;
            activities.Update(activity);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return due.Count;
    }
}
