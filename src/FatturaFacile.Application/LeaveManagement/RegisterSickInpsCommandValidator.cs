// <copyright file="RegisterSickInpsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="RegisterSickInpsCommand"/>.</summary>
public sealed partial class RegisterSickInpsCommandValidator : AbstractValidator<RegisterSickInpsCommand>
{
    private const decimal MinDays = 0.05m;

    private const decimal MaxDays = 366m;

    private const decimal MinHours = 0.25m;

    private const decimal MaxHours = 3000m;

    private const decimal MaxWaitingDays = 365m;

    /// <summary>Initializes a new instance of the <see cref="RegisterSickInpsCommandValidator"/> class.</summary>
    public RegisterSickInpsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.Required(context, "employee_id", c.EmployeeId);
            LmFieldRules.OneOf(context, "country", c.Country, LmCountries.All, required: false);
            LmFieldRules.OneOf(context, "leave_type", c.LeaveType, LmLeaveTypeCodes.All, required: false);
            LmFieldRules.Required(context, "start_date", c.StartDate);
            LmFieldRules.Required(context, "end_date", c.EndDate);
            if (c.StartDate is { } start && c.EndDate is { } end && end < start)
            {
                context.AddFailure("end_date", "The end date field must be a date after or equal to start date.");
            }

            LmFieldRules.Text(context, "half_day_or_hourly_duration", c.HalfDayOrHourlyDuration, 40, required: false);
            LmFieldRules.Range(context, "requested_days", c.RequestedDays, MinDays, MaxDays, required: false);
            LmFieldRules.Range(context, "requested_hours", c.RequestedHours, MinHours, MaxHours, required: false);
            LmFieldRules.Matches(context, "inps_medical_certificate_protocol_number", c.InpsMedicalCertificateProtocolNumber, Protocol);
            LmFieldRules.Text(context, "suva_claim_number", c.SuvaClaimNumber, 60, required: false);
            LmFieldRules.Text(context, "inail_claim_number", c.InailClaimNumber, 60, required: false);
            LmFieldRules.Range(context, "ijm_ktg_waiting_days", c.IjmKtgWaitingDays, 0m, MaxWaitingDays, required: false);
            LmFieldRules.Text(context, "ipg_eo_allowance_code", c.IpgEoAllowanceCode, 40, required: false);
            LmFieldRules.Text(context, "notes", c.Notes, 1000, required: false);
        });
    }

    [GeneratedRegex("^[A-Za-z0-9]{9}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Protocol { get; }
}
