// <copyright file="SetRpTargetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="SetRpTargetCommand"/>.</summary>
public sealed class SetRpTargetCommandValidator : AbstractValidator<SetRpTargetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetRpTargetCommandValidator"/> class.</summary>
    /// <param name="departments">The departments.</param>
    /// <param name="costCenters">The cost centers.</param>
    public SetRpTargetCommandValidator(IRepository<Department> departments, IRepository<CostCenter> costCenters)
    {
        this.Check<SetRpTargetCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "target_percent", command.TargetPercent, Presence.Required, 0m, 100m);
            if (command.DepartmentId.Or(fallback: null) is not null && command.CostCenterId.Or(fallback: null) is not null)
            {
                ContractRules.Add(failures, "department_id", "The department id field prohibits cost center id from being present.");
            }
        });
        this.CheckLookups<SetRpTargetCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.DepartmentId.Or(fallback: null) is { } departmentId && !await departments.AnyAsync(d => d.Id == departmentId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "department_id", "The selected department id is invalid.");
            }

            if (command.CostCenterId.Or(fallback: null) is { } costCenterId && !await costCenters.AnyAsync(c => c.Id == costCenterId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "cost_center_id", "The selected cost center id is invalid.");
            }
        });
    }
}
