// <copyright file="CalculateShortTimeClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="CalculateShortTimeClaimCommand"/>.</summary>
public sealed class CalculateShortTimeClaimCommandValidator : AbstractValidator<CalculateShortTimeClaimCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateShortTimeClaimCommandValidator"/> class.</summary>
    public CalculateShortTimeClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year.HasValue)
            {
                PayrollPeriodRules.CheckYear(command.Year.Value, context);
            }

            if (command.Month.HasValue)
            {
                PayrollPeriodRules.CheckMonth(command.Month.Value, context);
            }

            var employees = command.Employees;
            if (employees is null || employees.Count == 0)
            {
                context.AddFailure("employees", "The employees field is required.");
                return;
            }

            if (employees.Count > CalculateShortTimeClaimCommand.MaximumEmployees)
            {
                context.AddFailure("employees", "The employees field must not have more than 1000 items.");
                return;
            }

            var seen = new HashSet<Guid>();
            for (var index = 0; index < employees.Count; index++)
            {
                var position = index.ToString(CultureInfo.InvariantCulture);
                var prefix = "employees." + position + ".";
                var item = employees[index];
                if (item.EmployeeId is not { } employeeId)
                {
                    context.AddFailure(prefix + "employee_id", $"The employees.{position}.employee_id field is required.");
                }
                else if (!seen.Add(employeeId))
                {
                    context.AddFailure(prefix + "employee_id", $"The employees.{position}.employee_id field has a duplicate value.");
                }

                CheckHours(item.TargetHours, prefix + "target_hours", context);
                CheckHours(item.WorkedHours, prefix + "worked_hours", context);
                CheckHours(item.AbsenceHours, prefix + "absence_hours", context);
                CheckHours(item.OvertimeHours, prefix + "overtime_hours", context);
                if (item.RegularAllowances is < 0m)
                {
                    context.AddFailure(prefix + "regular_allowances", $"The employees.{position}.regular_allowances field must be at least 0.");
                }
            }
        });
    }

    private static void CheckHours(decimal? hours, string field, ValidationContext<CalculateShortTimeClaimCommand> context)
    {
        if (hours is < 0m or > CalculateShortTimeClaimCommand.MaximumHours)
        {
            context.AddFailure(field, $"The {field} field must be between 0 and 400.");
        }
    }
}
