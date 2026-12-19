// <copyright file="SubmitRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="SubmitRequestCommand"/>.</summary>
public sealed class SubmitRequestCommandValidator : AbstractValidator<SubmitRequestCommand>
{
    private const decimal MinDays = 0.05m;

    private const decimal MaxDays = 366m;

    private const decimal MinHours = 0.25m;

    private const decimal MaxHours = 3000m;

    /// <summary>Initializes a new instance of the <see cref="SubmitRequestCommandValidator"/> class.</summary>
    public SubmitRequestCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.Required(context, "employee_id", c.EmployeeId);
            LmFieldRules.OneOf(context, "country", c.Country, LmCountries.All, required: false);
            LmFieldRules.OneOf(context, "leave_type", c.LeaveType, LmLeaveTypeCodes.All, required: true);
            LmFieldRules.Required(context, "start_date", c.StartDate);
            LmFieldRules.Required(context, "end_date", c.EndDate);
            if (c.StartDate is { } start && c.EndDate is { } end && end < start)
            {
                context.AddFailure("end_date", "The end date field must be a date after or equal to start date.");
            }

            LmFieldRules.Text(context, "half_day_or_hourly_duration", c.HalfDayOrHourlyDuration, 40, required: false);
            LmFieldRules.OneOf(context, "duration_unit", c.DurationUnit, LmUnitModes.All, required: false);
            LmFieldRules.Range(context, "requested_days", c.RequestedDays, MinDays, MaxDays, required: false);
            LmFieldRules.Range(context, "requested_hours", c.RequestedHours, MinHours, MaxHours, required: false);
            LmFieldRules.Text(context, "legge_104_beneficiary_ref", c.Legge104BeneficiaryRef, 80, required: false);
            LmFieldRules.Text(context, "notes", c.Notes, 1000, required: false);
        });
    }
}
