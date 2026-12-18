// <copyright file="RebalanceRpAllocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="RebalanceRpAllocationCommand"/>.</summary>
public sealed class RebalanceRpAllocationCommandValidator : AbstractValidator<RebalanceRpAllocationCommand>
{
    private const int MaxShiftDays = 3650;

    /// <summary>Initializes a new instance of the <see cref="RebalanceRpAllocationCommandValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public RebalanceRpAllocationCommandValidator(IRepository<Employee> employees)
    {
        this.Check<RebalanceRpAllocationCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "strategy", command.Strategy, Presence.Required, RpRebalanceStrategies.All);
            var strategy = command.Strategy.Or(fallback: null);
            if (string.Equals(strategy, RpRebalanceStrategies.Reassign, StringComparison.Ordinal))
            {
                _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            }

            if (string.Equals(strategy, RpRebalanceStrategies.Split, StringComparison.Ordinal))
            {
                _ = ContractRules.Filled(failures, "split_date", command.SplitDate, Presence.Required);
            }

            ClmValidation.NotBefore(failures, "end_date", command.EndDate.Or(fallback: null), command.StartDate.Or(fallback: null), "start_date");
            if (command.ShiftDays.Or(fallback: null) is { } shift && Math.Abs(shift) > MaxShiftDays)
            {
                ContractRules.Add(failures, "shift_days", $"The shift days field must be between -{MaxShiftDays} and {MaxShiftDays}.");
            }

            ContractRules.Amount(failures, "allocated_hours_per_day", command.AllocatedHoursPerDay, Presence.Optional, 0m, 24m, minExclusive: true);
        });
        this.CheckLookups<RebalanceRpAllocationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.EmployeeId.Or(fallback: null) is { } employeeId && !await employees.AnyAsync(e => e.Id == employeeId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "employee_id", "The selected employee id is invalid.");
            }
        });
    }
}
