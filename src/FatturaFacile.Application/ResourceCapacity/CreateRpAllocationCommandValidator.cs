// <copyright file="CreateRpAllocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="CreateRpAllocationCommand"/>.</summary>
public sealed class CreateRpAllocationCommandValidator : AbstractValidator<CreateRpAllocationCommand>
{
    private const int MaxSkills = 20;

    /// <summary>Initializes a new instance of the <see cref="CreateRpAllocationCommandValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    /// <param name="projects">The projects.</param>
    public CreateRpAllocationCommandValidator(IRepository<Employee> employees, IRepository<PrjProject> projects)
    {
        this.Check<CreateRpAllocationCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            ContractRules.OneOf(failures, "booking_type", command.BookingType, Presence.Required, RpBookingTypes.All);
            var committed = RpBookingTypes.IsCommitted(command.BookingType.Or(fallback: null));
            if (committed)
            {
                _ = ContractRules.Filled(failures, "project_id", command.ProjectId, Presence.Required);
            }

            var start = command.StartDate.Or(fallback: null);
            var end = command.EndDate.Or(fallback: null);
            _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
            _ = ContractRules.Filled(failures, "end_date", command.EndDate, Presence.Required);
            ClmValidation.NotBefore(failures, "end_date", end, start, "start_date");
            ContractRules.Amount(failures, "allocated_hours_per_day", command.AllocatedHoursPerDay, Presence.Required, 0m, 24m, minExclusive: true);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
            ClmValidation.Uuids(failures, "required_skill_ids", command.RequiredSkillIds);
            if (command.RequiredSkillIds.Or(fallback: null) is { Count: > MaxSkills })
            {
                ContractRules.Add(failures, "required_skill_ids", $"The required skill ids field must not have more than {MaxSkills} items.");
            }
        });
        this.CheckLookups<CreateRpAllocationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.EmployeeId.Or(fallback: null) is { } employeeId && !await employees.AnyAsync(e => e.Id == employeeId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "employee_id", "The selected employee id is invalid.");
            }

            if (command.ProjectId.Or(fallback: null) is { } projectId && !await projects.AnyAsync(p => p.Id == projectId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "project_id", "The selected project id is invalid.");
            }
        });
    }
}
