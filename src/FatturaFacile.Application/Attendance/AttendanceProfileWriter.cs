// <copyright file="AttendanceProfileWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.TimeProfiles;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Writes the labour regime profile of an employee. The regime lives in the working time profile of human resources (one source of truth,
/// with its tamper-evident history); the attendance rules (telework, meal vouchers, geofence, badge) live in the attendance profile.
/// </summary>
/// <param name="rules">The labour rules before the change.</param>
/// <param name="profiles">The working time profiles.</param>
/// <param name="extras">The attendance rules of the employees.</param>
/// <param name="history">The history of the working time.</param>
/// <param name="protector">The protector of the salary.</param>
/// <param name="clock">The clock.</param>
public sealed class AttendanceProfileWriter(
    AttendanceProfiles rules,
    IRepository<TimeProfile> profiles,
    IRepository<AttEmployeeProfile> extras,
    TimeHistory history,
    ISecretProtector protector,
    TimeProvider clock)
{
    private const string EntityType = "TimeRecordingProfile";
    private const int MinutesPerHour = 60;
    private const int DaysPerWeek = 7;

    /// <summary>Applies the fields that were sent; the caller saves.</summary>
    /// <param name="request">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The waiver does not meet its requirements or the badge is taken.</exception>
    public Task ApplyAsync(SaveProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ApplyCoreAsync(request, cancellationToken);
    }

    private static string ToMoney(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string? Trimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Set<T>(Optional<T?> value, Action<T> assign)
        where T : struct
    {
        if (value.Or(fallback: null) is { } sent)
        {
            assign(sent);
        }
    }

    private static TimeProfile StartProfile(Guid userId, AttEmployeeRules current)
    {
        var workDays = current.DailyContractualMinutes <= 0 ? 5 : Math.Clamp((int)Math.Round(current.WeeklyContractualMinutes / (double)current.DailyContractualMinutes, MidpointRounding.AwayFromZero), 1, DaysPerWeek);
        return new TimeProfile
        {
            UserId = userId,
            Jurisdiction = current.Jurisdiction,
            WeeklyHours = decimal.Round(current.WeeklyContractualMinutes / (decimal)MinutesPerHour, 2, MidpointRounding.AwayFromZero),
            WorkDaysPerWeek = workDays,
        };
    }

    private static void ApplyContract(TimeProfile profile, SaveProfileCommand request)
    {
        Set(request.WeeklyContractualMinutes, minutes => profile.WeeklyHours = decimal.Round(minutes / (decimal)MinutesPerHour, 2, MidpointRounding.AwayFromZero));
        var weekly = (int)Math.Round(profile.WeeklyHours * MinutesPerHour, MidpointRounding.AwayFromZero);
        Set(request.ContractualDailyMinutes, daily => profile.WorkDaysPerWeek = Math.Clamp((int)Math.Round(weekly / (double)daily, MidpointRounding.AwayFromZero), 1, DaysPerWeek));
        Set(request.SwissMaxWeeklyLegalMinutes, minutes => profile.LegalMaxWeeklyHours = minutes / MinutesPerHour);
    }

    private static void ApplyConsent(TimeProfile profile, SaveProfileCommand request)
    {
        if (!request.GpsConsentAcceptedAt.HasValue)
        {
            return;
        }

        if (request.GpsConsentAcceptedAt.Value is { } text && AttRules.TryDate(text, out var instant))
        {
            profile.GeolocationEnabled = true;
            profile.PrivacyNoticeAcknowledgedAt = instant;
        }
        else
        {
            profile.GeolocationEnabled = false;
            profile.PrivacyNoticeAcknowledgedAt = null;
        }
    }

    private async Task ApplyCoreAsync(SaveProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = request.EmployeeId;
        var current = await rules.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        var profile = (await profiles.ListAsync(p => p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = profile is null;
        var before = profile is null ? null : TimeProfileViews.AuditValues(profile);
        profile ??= StartProfile(userId, current);

        var jurisdiction = request.Jurisdiction.Or(fallback: null) ?? current.Jurisdiction;
        profile.Jurisdiction = jurisdiction;
        var salary = ApplySalary(profile, request, current);
        ApplyRegime(profile, request, current, jurisdiction, salary);
        ApplyContract(profile, request);
        ApplyConsent(profile, request);

        if (created)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        await history.AppendAsync(
            new TimeAuditDraft(userId, EntityType, profile.Id, created ? TimeAuditRecord.Created : TimeAuditRecord.Modified, before, TimeProfileViews.AuditValues(profile), Reason: null),
            cancellationToken).ConfigureAwait(false);
        await ApplyExtrasAsync(userId, request, cancellationToken).ConfigureAwait(false);
    }

    private decimal? ApplySalary(TimeProfile profile, SaveProfileCommand request, AttEmployeeRules current)
    {
        if (!request.AnnualGrossSalaryChf.HasValue)
        {
            return current.AnnualGrossSalaryChf;
        }

        var sent = request.AnnualGrossSalaryChf.Value;
        profile.AnnualGrossSalaryProtected = sent is { } amount ? protector.Protect(ToMoney(amount)) : null;
        return sent;
    }

    private void ApplyRegime(TimeProfile profile, SaveProfileCommand request, AttEmployeeRules current, string jurisdiction, decimal? salary)
    {
        var wasWaiver = string.Equals(profile.Mode, TimeRecordingMode.Waived, StringComparison.Ordinal);
        var mode = profile.Mode;
        if (request.SwissSecoRegime.HasValue)
        {
            mode = AttTrackingModes.ModeOfRegime(request.SwissSecoRegime.Value);
        }
        else if (request.TrackingMode.Or(fallback: null) is { } tracking)
        {
            mode = AttTrackingModes.ToMode(tracking);
        }
        else if (request.IndividualWaiverSigned.Or(fallback: null) == false && wasWaiver)
        {
            mode = TimeRecordingMode.Detailed;
        }

        if (string.Equals(jurisdiction, AttJurisdictions.Italy, StringComparison.Ordinal))
        {
            mode = TimeRecordingMode.Detailed;
        }

        var signedDate = request.WaiverSignedAt.Or(fallback: null) is { } text && AttRules.TryDate(text, out var instant) ? TimeClock.LocalDay(instant) : (DateOnly?)null;
        var signed = request.IndividualWaiverSigned.Or(fallback: null) ?? (signedDate is not null || current.IsWaiver);
        if (string.Equals(mode, TimeRecordingMode.Waived, StringComparison.Ordinal))
        {
            if (!signed || (salary ?? 0m) <= SaveTimeProfileCommandValidator.WaiverMinimumAnnualSalary)
            {
                throw AttErrors.WaiverRequirementsNotMet(SaveTimeProfileCommandValidator.WaiverMinimumAnnualSalary);
            }

            profile.AgreementDate = signedDate ?? profile.AgreementDate ?? TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);
        }
        else if (wasWaiver)
        {
            profile.AgreementDate = null;
        }

        profile.Mode = mode;
    }

    private async Task ApplyExtrasAsync(Guid userId, SaveProfileCommand request, CancellationToken cancellationToken)
    {
        var stored = (await extras.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = stored is null;
        stored ??= new AttEmployeeProfile { UserId = userId };
        Set(request.IsCrossBorderCommuter, value => stored.IsCrossBorderCommuter = value);
        Set(request.TeleworkMaxPercentage, value => stored.TeleworkMaxPercentage = value);
        Set(request.MealVoucherEligible, value => stored.MealVoucherEligible = value);
        Set(request.MealVoucherMinWorkedMinutes, value => stored.MealVoucherMinWorkedMinutes = value);
        Set(request.GeofencingRequiredOnsite, value => stored.GeofencingRequiredOnsite = value);
        Set(request.AllowRemoteSmartWorking, value => stored.AllowRemoteSmartWorking = value);
        Set(request.AutoDeductMandatoryBreak, value => stored.AutoDeductMandatoryBreak = value);
        if (request.BadgeIdentifier.HasValue)
        {
            var badge = Trimmed(request.BadgeIdentifier.Value);
            if (badge is not null && await extras.AnyAsync(e => e.BadgeIdentifier == badge && e.UserId != userId, cancellationToken).ConfigureAwait(false))
            {
                throw AttErrors.BadgeTaken();
            }

            stored.BadgeIdentifier = badge;
        }

        if (created)
        {
            await extras.AddAsync(stored, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            extras.Update(stored);
        }
    }
}
