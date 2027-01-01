// <copyright file="CrmLeadNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Tells the sales representatives about their leads and activities.</summary>
/// <param name="dispatcher">The notification dispatcher.</param>
/// <param name="translator">The translator.</param>
public sealed class CrmLeadNotifier(NotificationDispatcher dispatcher, ITranslator translator)
{
    /// <summary>Tells a representative that a lead is theirs.</summary>
    /// <param name="userId">The representative.</param>
    /// <param name="lead">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AssignedAsync(Guid userId, CrmLead lead, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        return SendAsync(userId, "crm_lead_assigned", "crm.notifications.lead_assigned", Label(lead), $"/crm/leads/{lead.Id}", cancellationToken);
    }

    /// <summary>Tells a representative that a lead may already be known.</summary>
    /// <param name="userId">The representative.</param>
    /// <param name="lead">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DuplicateAsync(Guid userId, CrmLead lead, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lead);
        return SendAsync(userId, "crm_lead_duplicate", "crm.notifications.lead_duplicate", Label(lead), $"/crm/leads/{lead.Id}", cancellationToken);
    }

    /// <summary>Reminds the assignee of an activity.</summary>
    /// <param name="userId">The assignee.</param>
    /// <param name="activity">The activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReminderAsync(Guid userId, CrmActivity activity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(activity);
        return SendAsync(userId, "crm_activity_reminder", "crm.notifications.activity_reminder", activity.Subject, "/crm/activities", cancellationToken);
    }

    private static string Label(CrmLead lead)
    {
        var person = $"{lead.FirstName} {lead.LastName}".Trim();
        return person.Length > 0 ? person : lead.CompanyName ?? lead.Email ?? lead.Phone ?? "-";
    }

    private async Task SendAsync(Guid userId, string eventKey, string textKey, string subject, string url, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["subject"] = subject };
        var title = await translator.TranslateAsync(textKey + ".title", locale: null, parameters, cancellationToken).ConfigureAwait(false);
        var body = await translator.TranslateAsync(textKey + ".body", locale: null, parameters, cancellationToken).ConfigureAwait(false);
        await dispatcher.DispatchAsync(new NotificationDispatch(userId, eventKey, "crm", title ?? subject, body ?? subject, url), cancellationToken).ConfigureAwait(false);
    }
}
