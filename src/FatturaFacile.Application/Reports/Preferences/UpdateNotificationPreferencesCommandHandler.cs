// <copyright file="UpdateNotificationPreferencesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// Handles <see cref="UpdateNotificationPreferencesCommand"/>: the preference of the user is replaced, or created on the first
/// save, and the change is added to the audit trail.
/// </summary>
/// <param name="preferences">The preferences.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The audit trail writer.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateNotificationPreferencesCommandHandler(
    IRepository<NotificationPreference> preferences,
    ReportAccess access,
    ReportAuditWriter audit,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateNotificationPreferencesCommand, NotificationPreferenceDto>
{
    /// <inheritdoc/>
    public Task<NotificationPreferenceDto> Handle(UpdateNotificationPreferencesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static NotificationPreferenceSettings ToSettings(UpdateNotificationPreferencesCommand c) => new()
    {
        Enabled = c.Enabled!.Value,
        Frequency = c.Frequency!,
        CustomCron = c.CustomCron,
        SendTime = c.SendTime!,
        DayOfWeek = c.DayOfWeek,
        DayOfMonth = c.DayOfMonth,
        Language = c.Language!,
        IncludeDashboard = c.IncludeDashboard!.Value,
        IncludeBilling = c.IncludeBilling!.Value,
        IncludeDeadlines = c.IncludeDeadlines!.Value,
        IncludeCrm = c.IncludeCrm!.Value,
        IncludeCalendar = c.IncludeCalendar!.Value,
        IncludeInventory = c.IncludeInventory!.Value,
        IncludeSupport = c.IncludeSupport!.Value,
        IncludeNews = c.IncludeNews!.Value,
        IncludeInsights = c.IncludeInsights!.Value,
    };

    private async Task<NotificationPreferenceDto> HandleCoreAsync(UpdateNotificationPreferencesCommand command, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var userId = access.RequireUser();
        var existing = (await preferences.ListAsync(p => p.TenantId == tenantId && p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var preference = existing is null ? null : await preferences.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        var isNew = preference is null;
        if (preference is null)
        {
            preference = new NotificationPreference(userId);
            preference.AssignTenant(tenantId);
            await preferences.AddAsync(preference, cancellationToken).ConfigureAwait(false);
        }

        preference.Apply(ToSettings(command));
        await audit.RecordAsync(
            new ReportAuditEntry(isNew ? ReportAuditEvents.PreferenceCreated : ReportAuditEvents.PreferenceUpdated)
            {
                UserId = userId,
                RecipientEmail = currentUser.Email,
                Metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["frequency"] = preference.Frequency,
                    ["send_time"] = preference.SendTime,
                    ["language"] = preference.Language,
                    ["enabled"] = preference.Enabled,
                },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReportPresenter.Present(preference, saved: true);
    }
}
