// <copyright file="GetNotificationPreferencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using MediatR;

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// Handles <see cref="GetNotificationPreferencesQuery"/>.
/// </summary>
/// <param name="access">The report access.</param>
/// <param name="reader">The settings reader.</param>
public sealed class GetNotificationPreferencesQueryHandler(ReportAccess access, ReportSettingsReader reader)
    : IRequestHandler<GetNotificationPreferencesQuery, NotificationPreferencesViewDto>
{
    /// <inheritdoc/>
    public Task<NotificationPreferencesViewDto> Handle(GetNotificationPreferencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<NotificationPreferencesViewDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var userId = access.RequireUser();
        var tenant = await reader.FindTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var settings = await reader.SettingsAsync(tenantId, tenant, cancellationToken).ConfigureAwait(false);
        var preference = await reader.PreferenceAsync(tenantId, userId, settings.Value, tenant, cancellationToken).ConfigureAwait(false);
        return new NotificationPreferencesViewDto(
            ReportPresenter.Present(preference.Value, preference.Saved),
            ReportPresenter.Present(settings.Value, settings.Saved),
            ReportModules.All,
            ReportLanguages.Supported,
            ReportFrequencies.All);
    }
}
