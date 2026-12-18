// <copyright file="RecalculateRpSnapshotsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="RecalculateRpSnapshotsCommand"/>.</summary>
public sealed class RecalculateRpSnapshotsCommandValidator : AbstractValidator<RecalculateRpSnapshotsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecalculateRpSnapshotsCommandValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public RecalculateRpSnapshotsCommandValidator(IRepository<Employee> employees)
    {
        this.Check<RecalculateRpSnapshotsCommand>((command, failures) =>
        {
            var from = command.From.Or(fallback: null);
            var to = command.To.Or(fallback: null);
            _ = ContractRules.Filled(failures, "from", command.From, Presence.Required);
            _ = ContractRules.Filled(failures, "to", command.To, Presence.Required);
            ClmValidation.NotBefore(failures, "to", to, from, "from");
            if (from is { } start && to is { } end && end > start.AddYears(1))
            {
                ContractRules.Add(failures, "to", "The to field must be a date before or equal to one year after from.");
            }
        });
        this.CheckLookups<RecalculateRpSnapshotsCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.EmployeeId.Or(fallback: null) is { } employeeId && !await employees.AnyAsync(e => e.Id == employeeId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "employee_id", "The selected employee id is invalid.");
            }
        });
    }
}
