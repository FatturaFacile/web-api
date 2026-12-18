// <copyright file="AttendanceViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>Builds the responses of the time clock.</summary>
/// <param name="events">The clock events.</param>
/// <param name="timeViews">The views of the working time.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AttendanceViews(IRepository<ClockEvent> events, TimeViews timeViews, IMapper mapper)
{
    /// <summary>Shows a monthly closure.</summary>
    /// <param name="row">The closure.</param>
    /// <returns>The view.</returns>
    public static AttClosureDto Closure(AttMonthClosure row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new AttClosureDto
        {
            Id = row.Id,
            EmployeeId = row.UserId,
            Year = row.Year,
            Month = row.Month,
            Jurisdiction = row.Jurisdiction,
            Totals = JsonSerializer.Deserialize<JsonElement>(row.Totals),
            PayrollPayload = JsonSerializer.Deserialize<JsonElement>(row.PayrollPayload),
            ClosedByUserId = row.ClosedByUserId,
            ClosedAt = TimeClock.FormatUtc(row.ClosedAt),
        };
    }

    /// <summary>Shows an entry of the history of the working time.</summary>
    /// <param name="row">The entry.</param>
    /// <returns>The view.</returns>
    public static AttAuditLogDto Audit(TimeAuditRecord row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new AttAuditLogDto
        {
            Id = row.Id,
            TimeEntryId = row.EntityId,
            EmployeeId = row.UserId,
            Action = AttAuditActions.FromRecord(row.Action),
            EntityType = row.EntityType,
            OldValues = row.BeforeValues,
            NewValues = row.AfterValues,
            Reason = row.Reason,
            PerformedByUserId = row.ActorId,
            PerformedByName = row.ActorName,
            PerformedAt = TimeClock.FormatUtc(row.OccurredAt),
        };
    }

    /// <summary>Shows a punch with its attendance detail.</summary>
    /// <param name="value">The clock event.</param>
    /// <param name="detail">The attendance detail, null for an event recorded by the working time of human resources.</param>
    /// <returns>The view.</returns>
    public static AttClockEventDto EventDetail(ClockEvent value, AttClockDetail? detail)
    {
        ArgumentNullException.ThrowIfNull(value);
        var manual = detail?.IsManualCorrection ?? string.Equals(value.Source, ClockSources.Manual, StringComparison.Ordinal);
        return new AttClockEventDto
        {
            Id = value.Id,
            EmployeeId = value.UserId,
            WorkDate = AttendanceMappingHelpers.Day(detail?.WorkDate ?? TimeClock.LocalDay(value.OccurredAt)),
            OccurredAt = TimeClock.FormatUtc(value.OccurredAt),
            OccurredAtLocal = TimeClock.Format(value.OccurredAt),
            Timezone = TimeClock.ZoneId,
            EventType = AttPunchKinds.FromEventType(value.EventType),
            WorkMode = detail?.WorkMode ?? AttWorkModes.FromLocation(value.WorkLocation),
            Channel = detail?.Channel ?? AttChannels.FromSource(value.Source),
            GeoLatitude = (double?)value.GpsLat,
            GeoLongitude = (double?)value.GpsLng,
            GeoAccuracyMeters = detail?.AccuracyMeters,
            VirtualGeofenceSiteId = detail?.SiteId,
            IsWithinGeofence = detail?.IsWithinGeofence,
            WifiSsidMatched = detail?.WifiSsidMatched ?? false,
            BadgeOrDeviceIdentifier = detail?.BadgeOrDeviceIdentifier,
            IsManualCorrection = manual,
            CorrectionRequestId = detail?.CorrectionRequestId,
            AnomalyReason = detail?.AnomalyReason,
            RecordedByUserId = value.CreatedBy,
            IpAddress = detail?.IpAddress,
            DeviceInfo = detail?.DeviceInfo ?? value.SourceDevice,
            Notes = value.Note,
            Status = manual ? "rectified" : "recorded",
        };
    }

    /// <summary>Shows the labour rules of an employee.</summary>
    /// <param name="rules">The rules.</param>
    /// <returns>The view.</returns>
    public static AttProfileDto Profile(AttEmployeeRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var extras = rules.Extras;
        return new AttProfileDto
        {
            Id = rules.StoredId,
            IsDefault = rules.IsDefault,
            EmployeeId = rules.UserId,
            Jurisdiction = rules.Jurisdiction,
            CountryRegime = rules.Jurisdiction,
            RecordingMode = rules.RecordingMode,
            GeolocationEnabled = rules.GeolocationEnabled,
            GpsConsentAcceptedAt = AttendanceMappingHelpers.Instant(rules.PrivacyNoticeAcknowledgedAt),
            Timezone = TimeClock.ZoneId,
            SwissSecoRegime = rules.Regime,
            EffectiveRegime = rules.Regime,
            TrackingMode = rules.RecordingMode switch
            {
                "Simplified" => "simplified_daily_total",
                "Waived" => "exempt_waiver",
                _ => "standard_detailed",
            },
            IndividualWaiverSigned = rules.IsWaiver,
            WaiverSignedAt = rules.IsWaiver && rules.AgreementDate is { } signed ? AttendanceMappingHelpers.Day(signed) : null,
            AnnualGrossSalaryChf = (double?)rules.AnnualGrossSalaryChf,
            WeeklyContractualMinutes = rules.WeeklyContractualMinutes,
            ContractualWeeklyMinutes = rules.WeeklyContractualMinutes,
            ContractualDailyMinutes = rules.DailyContractualMinutes,
            SwissMaxWeeklyLegalMinutes = rules.LegalMaxWeeklyMinutes,
            IsCrossBorderCommuter = extras.IsCrossBorderCommuter,
            TeleworkMaxPercentage = (double)extras.TeleworkMaxPercentage,
            MealVoucherEligible = extras.MealVoucherEligible,
            MealVoucherMinWorkedMinutes = extras.MealVoucherMinWorkedMinutes,
            GeofencingRequiredOnsite = extras.GeofencingRequiredOnsite,
            AllowRemoteSmartWorking = extras.AllowRemoteSmartWorking,
            AutoDeductMandatoryBreak = extras.AutoDeductMandatoryBreak,
            BadgeIdentifier = extras.BadgeIdentifier,
        };
    }

    /// <summary>Builds the result of a punch.</summary>
    /// <param name="recorded">The punch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<AttPunchResultDto> PunchAsync(AttPunchRecorded recorded, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recorded);
        return PunchCoreAsync(recorded, cancellationToken);
    }

    /// <summary>Adds up the day of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="day">The local day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    public async Task<AttDayTotalsDto> DayAsync(Guid userId, DateOnly day, CancellationToken cancellationToken)
    {
        var start = TimeClock.StartOfDayUtc(day.AddDays(-1));
        var end = TimeClock.StartOfDayUtc(day.AddDays(2));
        var rows = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var figures = AttendanceDays.Walk(rows).FirstOrDefault(f => f.Day == day);
        return new AttDayTotalsDto
        {
            WorkDate = day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            WorkedMinutes = figures?.WorkedMinutes ?? 0,
            BreakMinutes = figures?.BreakMinutes ?? 0,
            State = figures?.State ?? AttendanceDays.ClockedOut,
            Open = figures?.IsOpen ?? false,
        };
    }

    /// <summary>Shows a site.</summary>
    /// <param name="row">The site.</param>
    /// <returns>The view.</returns>
    public AttSiteDto Site(AttGeofenceSite row) => mapper.Map<AttSiteDto>(row);

    /// <summary>Shows a configuration.</summary>
    /// <param name="row">The configuration.</param>
    /// <param name="isDefault">Whether it was never saved.</param>
    /// <returns>The view.</returns>
    public AttSettingDto Setting(AttSetting row, bool isDefault) => mapper.Map<AttSettingDto>(row) with { IsDefault = isDefault, Id = isDefault ? null : row?.Id };

    /// <summary>Shows a timesheet.</summary>
    /// <param name="row">The timesheet.</param>
    /// <returns>The view.</returns>
    public AttTimesheetDto Timesheet(AttTimesheet row) => mapper.Map<AttTimesheetDto>(row);

    /// <summary>Shows a correction request.</summary>
    /// <param name="row">The request.</param>
    /// <param name="employee">The employee, when known.</param>
    /// <returns>The view.</returns>
    public AttCorrectionDto Correction(AttCorrection row, AttEmployeeDto? employee) => mapper.Map<AttCorrectionDto>(row) with { Employee = employee };

    /// <summary>Shows the balances of the time bank.</summary>
    /// <param name="row">The balances.</param>
    /// <returns>The view.</returns>
    public AttTimeBankLedgerDto Ledger(AttTimeBankLedger row) => mapper.Map<AttTimeBankLedgerDto>(row);

    /// <summary>Shows a posting of the time bank.</summary>
    /// <param name="row">The posting.</param>
    /// <returns>The view.</returns>
    public AttTimeBankTransactionDto Transaction(AttTimeBankTransaction row) => mapper.Map<AttTimeBankTransactionDto>(row);

    /// <summary>Shows a clock event.</summary>
    /// <param name="value">The event.</param>
    /// <returns>The view.</returns>
    public ClockEventDto Event(ClockEvent value) => timeViews.View(value);

    private async Task<AttPunchResultDto> PunchCoreAsync(AttPunchRecorded recorded, CancellationToken cancellationToken) => new()
    {
        Event = timeViews.View(recorded.Event),
        Attendance = mapper.Map<AttClockDetailDto>(recorded.Detail),
        Duplicate = recorded.Duplicate,
        Day = await DayAsync(recorded.Detail.UserId, recorded.Detail.WorkDate, cancellationToken).ConfigureAwait(false),
    };
}
