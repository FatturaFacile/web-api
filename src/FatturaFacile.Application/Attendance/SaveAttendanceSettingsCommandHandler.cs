// <copyright file="SaveAttendanceSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="SaveAttendanceSettingsCommand"/>.</summary>
/// <param name="settings">The company configuration.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveAttendanceSettingsCommandHandler(AttendanceSettings settings, AttendanceViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAttendanceSettingsCommand, AttSettingDto>
{
    /// <inheritdoc/>
    public Task<AttSettingDto> Handle(SaveAttendanceSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttSettingDto> HandleCoreAsync(SaveAttendanceSettingsCommand request, CancellationToken cancellationToken)
    {
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var exists = await settings.ExistsAsync(setting, cancellationToken).ConfigureAwait(false);
        setting.DefaultCountryRegime = request.DefaultCountryRegime.Or(fallback: null) ?? setting.DefaultCountryRegime;
        setting.StandardDailyMinutes = request.StandardDailyMinutes.Or(fallback: null) ?? setting.StandardDailyMinutes;
        setting.StandardWeeklyMinutes = request.StandardWeeklyMinutes.Or(fallback: null) ?? setting.StandardWeeklyMinutes;
        setting.AnnualOvertimeCapMinutes = request.AnnualOvertimeCapMinutes.Or(fallback: null) ?? setting.AnnualOvertimeCapMinutes;
        setting.GeofenceEnforcementMode = request.GeofenceEnforcementMode.Or(fallback: null) ?? setting.GeofenceEnforcementMode;
        setting.GpsPrivacyDisclosureKey = request.GpsPrivacyDisclosureKey.Or(fallback: null) ?? setting.GpsPrivacyDisclosureKey;
        setting.RetentionLockYears = Math.Max(AttSetting.MinimumRetentionYears, request.RetentionLockYears.Or(fallback: null) ?? setting.RetentionLockYears);
        await settings.StoreAsync(setting, exists, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.Setting(setting, isDefault: false);
    }
}
