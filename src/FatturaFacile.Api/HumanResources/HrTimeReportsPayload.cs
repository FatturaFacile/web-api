// <copyright file="HrTimeReportsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.TimeClockDetails;
using FatturaFacile.Application.HumanResources.TimeProfiles;
using FatturaFacile.Application.HumanResources.Timesheets;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the working time profile, meal, punch and timesheet endpoints.</summary>
public static class HrTimeReportsPayload
{
    /// <summary>Reads the body of <see cref="SaveTimeProfileCommand"/>.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTimeProfileCommand> ProfileAsync(Guid userId, JsonElement body, IValidator<SaveTimeProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTimeProfileCommand
        {
            UserId = userId,
            Mode = reader.ReadString(body, "mode"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            AgreementDate = reader.ReadDateOnly(body, "agreement_date"),
            AgreementValidFrom = reader.ReadDateOnly(body, "agreement_valid_from"),
            AgreementValidTo = reader.ReadDateOnly(body, "agreement_valid_to"),
            AgreementBasis = reader.ReadString(body, "agreement_basis"),
            AutonomyPercent = reader.ReadInt(body, "autonomy_percent"),
            CollectiveAgreementReference = reader.ReadString(body, "collective_agreement_reference"),
            AnnualGrossSalary = reader.ReadDecimal(body, "annual_gross_salary"),
            LegalMaxWeeklyHours = reader.ReadInt(body, "legal_max_weekly_hours"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            WorkDaysPerWeek = reader.ReadInt(body, "work_days_per_week"),
            HireDate = reader.ReadDateOnly(body, "hire_date"),
            TerminationDate = reader.ReadDateOnly(body, "termination_date"),
            Canton = reader.ReadString(body, "canton"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="BookMealCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BookMealCommand> MealAsync(JsonElement body, IValidator<BookMealCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BookMealCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            MealType = reader.ReadString(body, "meal_type"),
            OccurredAt = reader.ReadString(body, "occurred_at"),
            Source = reader.ReadString(body, "source"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ImportTimePunchesCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportTimePunchesCommand> PunchesAsync(JsonElement body, IValidator<ImportTimePunchesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "punches");
        var punches = items.Or(fallback: null) is { } sent
            ? (IReadOnlyList<PunchInput>)[.. sent.Select((item, index) => Punch(reader, item, index))]
            : null;
        var command = new ImportTimePunchesCommand
        {
            ReaderId = reader.ReadString(body, "reader_id"),
            Source = reader.ReadString(body, "source"),
            Punches = items.HasValue ? new Optional<IReadOnlyList<PunchInput>?>(punches) : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SubmitTimesheetCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitTimesheetCommand> TimesheetAsync(JsonElement body, IValidator<SubmitTimesheetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitTimesheetCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            WorkDate = reader.ReadDateOnly(body, "work_date"),
            RegularHours = reader.ReadDecimal(body, "regular_hours"),
            OvertimeHours = reader.ReadDecimal(body, "overtime_hours"),
            BillableHours = reader.ReadDecimal(body, "billable_hours"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            TaskId = reader.ReadGuid(body, "task_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            Description = reader.ReadString(body, "description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PunchInput Punch(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"punches.{index}.");
        return new PunchInput
        {
            ExternalId = reader.ReadString(item, "external_id", prefix + "external_id"),
            BadgeCode = reader.ReadString(item, "badge_code", prefix + "badge_code"),
            EmployeeId = reader.ReadGuid(item, "employee_id", prefix + "employee_id"),
            OccurredAt = reader.ReadString(item, "occurred_at", prefix + "occurred_at"),
            PunchType = reader.ReadString(item, "punch_type", prefix + "punch_type"),
            MealType = reader.ReadString(item, "meal_type", prefix + "meal_type"),
        };
    }
}
