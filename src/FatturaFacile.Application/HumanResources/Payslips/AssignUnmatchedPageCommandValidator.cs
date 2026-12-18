// <copyright file="AssignUnmatchedPageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Validates <see cref="AssignUnmatchedPageCommand"/>.</summary>
public sealed class AssignUnmatchedPageCommandValidator : AbstractValidator<AssignUnmatchedPageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignUnmatchedPageCommandValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public AssignUnmatchedPageCommandValidator(IRepository<Employee> employees)
    {
        ArgumentNullException.ThrowIfNull(employees);
        this.Check<AssignUnmatchedPageCommand>((command, failures) =>
        {
            if (command.EmployeeId.Or(fallback: null) is null)
            {
                ContractRules.Add(failures, "employee_id", "The employee id field is required.");
            }

            if (command.Page.Or(fallback: null) is null)
            {
                ContractRules.Add(failures, "page", "The page field is required.");
            }
        });
        this.CheckLookups<AssignUnmatchedPageCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.EmployeeId.Or(fallback: null) is { } id && !await employees.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "employee_id", "The selected employee id is invalid.");
            }
        });
    }
}
