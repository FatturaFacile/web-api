// <copyright file="AttendanceOfficePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Attendance;

/// <summary>Reads the bodies of the profile, kiosk and terminal endpoints.</summary>
public static class AttendanceOfficePayload
{
    /// <summary>Reads the body of a profile; "country_regime" and "contractual_weekly_minutes" are aliases.</summary>
    /// <param name="employeeId">The person.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveProfileCommand> ProfileAsync(Guid employeeId, JsonElement body, IValidator<SaveProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveProfileCommand
        {
            EmployeeId = employeeId,
            Jurisdiction = First(reader.ReadString(body, "jurisdiction"), reader.ReadString(body, "country_regime")),
            SwissSecoRegime = reader.ReadString(body, "swiss_seco_regime"),
            TrackingMode = reader.ReadString(body, "tracking_mode"),
            IndividualWaiverSigned = reader.ReadBoolean(body, "individual_waiver_signed"),
            WaiverSignedAt = reader.ReadString(body, "waiver_signed_at"),
            AnnualGrossSalaryChf = reader.ReadDecimal(body, "annual_gross_salary_chf"),
            WeeklyContractualMinutes = First(reader.ReadInt(body, "weekly_contractual_minutes"), reader.ReadInt(body, "contractual_weekly_minutes")),
            ContractualDailyMinutes = reader.ReadInt(body, "contractual_daily_minutes"),
            SwissMaxWeeklyLegalMinutes = reader.ReadInt(body, "swiss_max_weekly_legal_minutes"),
            IsCrossBorderCommuter = reader.ReadBoolean(body, "is_cross_border_commuter"),
            TeleworkMaxPercentage = reader.ReadDecimal(body, "telework_max_percentage"),
            MealVoucherEligible = reader.ReadBoolean(body, "meal_voucher_eligible"),
            MealVoucherMinWorkedMinutes = reader.ReadInt(body, "meal_voucher_min_worked_minutes"),
            GeofencingRequiredOnsite = reader.ReadBoolean(body, "geofencing_required_onsite"),
            AllowRemoteSmartWorking = reader.ReadBoolean(body, "allow_remote_smart_working"),
            AutoDeductMandatoryBreak = reader.ReadBoolean(body, "auto_deduct_mandatory_break"),
            GpsConsentAcceptedAt = reader.ReadString(body, "gps_consent_accepted_at"),
            BadgeIdentifier = reader.ReadString(body, "badge_identifier"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a batch of swipes from a hardware terminal.</summary>
    /// <param name="token">The token of the terminal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IngestTerminalEventsCommand> EventsAsync(string? token, JsonElement body, IValidator<IngestTerminalEventsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var array = reader.ReadArray(body, "events");
        var swipes = new List<AttTerminalSwipe>();
        if (array.Value is { } elements)
        {
            for (var index = 0; index < elements.Count; index++)
            {
                swipes.Add(Swipe(reader, elements[index], index, string.Create(CultureInfo.InvariantCulture, $"events.{index}."), withInstant: true));
            }
        }

        return reader.EnsureTypesAsync(new IngestTerminalEventsCommand(token, swipes), validator, cancellationToken);
    }

    /// <summary>Reads the body of one swipe at a kiosk.</summary>
    /// <param name="token">The token of the kiosk.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<KioskClockCommand> KioskAsync(string? token, JsonElement body, IValidator<KioskClockCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new KioskClockCommand(token, Swipe(reader, body, 0, string.Empty, withInstant: false)), validator, cancellationToken);
    }

    private static Optional<T> First<T>(Optional<T> preferred, Optional<T> alias) => preferred.HasValue ? preferred : alias;

    private static AttTerminalSwipe Swipe(JsonFieldReader reader, JsonElement item, int index, string prefix, bool withInstant) => new()
    {
        Index = index,
        ExternalId = reader.ReadString(item, "external_id", prefix + "external_id"),
        BadgeIdentifier = reader.ReadString(item, "badge_identifier", prefix + "badge_identifier"),
        EventType = reader.ReadString(item, "event_type", prefix + "event_type"),
        OccurredAt = withInstant ? reader.ReadString(item, "occurred_at", prefix + "occurred_at") : default,
        WorkMode = reader.ReadString(item, "work_mode", prefix + "work_mode"),
    };
}
