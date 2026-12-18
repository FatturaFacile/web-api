// <copyright file="ListRpProfilesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="ListRpProfilesQuery"/>.</summary>
public sealed class ListRpProfilesQueryValidator : AbstractValidator<ListRpProfilesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRpProfilesQueryValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public ListRpProfilesQueryValidator(IRepository<Employee> employees)
    {
        this.Check<ListRpProfilesQuery>((query, failures) =>
        {
            RpFilters.Uuid(failures, "employee_id", query.EmployeeId);
            RpFilters.Uuid(failures, "skill_id", query.SkillId);
        });
        this.CheckLookups<ListRpProfilesQuery>(async (query, failures, cancellationToken) =>
        {
            if (RpFilters.Id(query.EmployeeId) is { } id && !await employees.AnyAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "employee_id", "The selected employee id is invalid.");
            }
        });
    }
}
