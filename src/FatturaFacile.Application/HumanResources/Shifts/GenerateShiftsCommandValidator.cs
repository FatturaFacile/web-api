// <copyright file="GenerateShiftsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="GenerateShiftsCommand"/>.</summary>
public sealed class GenerateShiftsCommandValidator : AbstractValidator<GenerateShiftsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateShiftsCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public GenerateShiftsCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<GenerateShiftsCommand>((command, failures) =>
        {
            ShiftPeriodRules.Check(failures, command.From, command.To);
            if (command.EmployeeIds.HasValue && command.EmployeeIds.Value is null)
            {
                ContractRules.Add(failures, "employee_ids", "The employee ids field must be an array.");
            }
            else if (command.EmployeeIds.Value is { Count: > ShiftValidation.MaximumEmployees })
            {
                ContractRules.Add(failures, "employee_ids", string.Create(CultureInfo.InvariantCulture, $"The employee ids field must not have more than {ShiftValidation.MaximumEmployees} items."));
            }
        });
        this.CheckLookups<GenerateShiftsCommand>(async (command, failures, cancellationToken) =>
        {
            var list = command.EmployeeIds.Or(fallback: null);
            for (var index = 0; list is not null && index < list.Count; index++)
            {
                if (list[index] is { } id)
                {
                    await hr.EmployeeAsync(failures, string.Create(CultureInfo.InvariantCulture, $"employee_ids.{index}"), new Optional<Guid?>(id), cancellationToken).ConfigureAwait(false);
                }
            }
        });
    }
}
