// <copyright file="CloseMonthCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="CloseMonthCommand"/>.</summary>
public sealed class CloseMonthCommandValidator : AbstractValidator<CloseMonthCommand>
{
    private const int MaxEmployees = 1000;
    private const int MaxApproved = 100000;

    /// <summary>Initializes a new instance of the <see cref="CloseMonthCommandValidator"/> class.</summary>
    public CloseMonthCommandValidator()
    {
        this.Check<CloseMonthCommand>((command, failures) =>
        {
            ContractRules.WholeNumber(failures, "year", command.Year, Presence.Required, AttPeriodRules.MinYear);
            AttRules.Range(failures, "year", command.Year, AttPeriodRules.MinYear, AttPeriodRules.MaxYear);
            ContractRules.WholeNumber(failures, "month", command.Month, Presence.Required, 1);
            AttRules.Range(failures, "month", command.Month, 1, 12);
            ContractRules.OneOf(failures, "default_mode", command.DefaultMode, Presence.Optional, AttCompensationModes.All);
            if (command.EmployeeIds.Or(fallback: null) is { } ids && EmployeeIdsProblem(ids) is { } problem)
            {
                ContractRules.Add(failures, "employee_ids", problem);
            }

            if (command.Allocations.Count > MaxEmployees)
            {
                ContractRules.Add(failures, "allocations", "The allocations field must not have more than 1000 items.");
            }

            var seen = new HashSet<Guid>();
            foreach (var allocation in command.Allocations)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"allocations.{allocation.Index}");
                if (ContractRules.Filled(failures, $"{prefix}.employee_id", allocation.EmployeeId, Presence.Required) && !seen.Add(allocation.EmployeeId.Value!.Value))
                {
                    ContractRules.Add(failures, $"{prefix}.employee_id", "The allocation employee id field has a duplicate value.");
                }

                ContractRules.OneOf(failures, $"{prefix}.mode", allocation.Mode, Presence.Required, AttCompensationModes.All);
                ContractRules.WholeNumber(failures, $"{prefix}.approved_minutes", allocation.ApprovedMinutes, Presence.Optional, 0);
                AttRules.Range(failures, $"{prefix}.approved_minutes", allocation.ApprovedMinutes, 0, MaxApproved);
            }
        });
    }

    private static string? EmployeeIdsProblem(IReadOnlyCollection<Guid> ids)
    {
        return ids.Count switch
        {
            < 1 => "The employee ids field must have at least 1 items.",
            > MaxEmployees => "The employee ids field must not have more than 1000 items.",
            _ => ids.ToHashSet().Count == ids.Count ? null : "The employee ids field has a duplicate value.",
        };
    }
}
