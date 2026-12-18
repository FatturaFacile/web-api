// <copyright file="GetAttendanceSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="GetAttendanceSettingsQuery"/>.</summary>
/// <param name="settings">The company configuration.</param>
/// <param name="views">The views.</param>
public sealed class GetAttendanceSettingsQueryHandler(AttendanceSettings settings, AttendanceViews views)
    : IRequestHandler<GetAttendanceSettingsQuery, AttSettingDto>
{
    /// <inheritdoc/>
    public Task<AttSettingDto> Handle(GetAttendanceSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AttSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var stored = await settings.ExistsAsync(setting, cancellationToken).ConfigureAwait(false);
        return views.Setting(setting, !stored);
    }
}
