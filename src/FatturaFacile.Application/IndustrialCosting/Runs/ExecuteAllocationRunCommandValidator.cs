// <copyright file="ExecuteAllocationRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Validates <see cref="ExecuteAllocationRunCommand"/>.</summary>
public sealed class ExecuteAllocationRunCommandValidator : AbstractValidator<ExecuteAllocationRunCommand>
{
    private const decimal MaxHours = 100_000_000m;

    /// <summary>Initializes a new instance of the <see cref="ExecuteAllocationRunCommandValidator"/> class.</summary>
    public ExecuteAllocationRunCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "period_year", command.PeriodYear, Presence.Required, 2000, 2100);
            ClmValidation.Whole(failures, "period_month", command.PeriodMonth, Presence.Required, 1, 12);
            ContractRules.OneOf(failures, "accounting_standard", command.AccountingStandard, Presence.Required, AccountingStandards.All);
            ContractRules.OneOf(failures, "allocation_method", command.AllocationMethod, Presence.Required, AllocationMethods.All);
            if (command.Hours.Count > 500)
            {
                ContractRules.Add(failures, "hours", "The hours field must not have more than 500 items.");
            }

            for (var index = 0; index < command.Hours.Count; index++)
            {
                var prefix = "hours." + index.ToString(CultureInfo.InvariantCulture) + ".";
                var row = command.Hours[index];
                _ = ContractRules.Filled(failures, prefix + "cost_center_id", row.CostCenterId, Presence.Required);
                ContractRules.Amount(failures, prefix + "actual_hours", row.ActualHours, Presence.Optional, 0m, MaxHours);
                ContractRules.Amount(failures, prefix + "standard_hours_allowed", row.StandardHoursAllowed, Presence.Optional, 0m, MaxHours);
            }
        });
    }
}
