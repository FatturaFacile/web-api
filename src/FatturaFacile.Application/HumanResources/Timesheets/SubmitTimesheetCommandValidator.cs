// <copyright file="SubmitTimesheetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Validates <see cref="SubmitTimesheetCommand"/>.</summary>
public sealed class SubmitTimesheetCommandValidator : AbstractValidator<SubmitTimesheetCommand>
{
    private const decimal MaximumHours = 24m;

    /// <summary>Initializes a new instance of the <see cref="SubmitTimesheetCommandValidator"/> class.</summary>
    public SubmitTimesheetCommandValidator()
    {
        this.Check<SubmitTimesheetCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "work_date", command.WorkDate, Presence.Required);
            ContractRules.Amount(failures, "regular_hours", command.RegularHours, Presence.Required, 0m, MaximumHours);
            ContractRules.Amount(failures, "overtime_hours", command.OvertimeHours, Presence.Optional, 0m, MaximumHours);
            ContractRules.Amount(failures, "billable_hours", command.BillableHours, Presence.Optional, 0m, MaximumHours);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 1000);
        });
    }
}
