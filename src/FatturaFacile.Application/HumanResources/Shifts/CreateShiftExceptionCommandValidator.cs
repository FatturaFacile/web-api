// <copyright file="CreateShiftExceptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="CreateShiftExceptionCommand"/>.</summary>
public sealed class CreateShiftExceptionCommandValidator : AbstractValidator<CreateShiftExceptionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateShiftExceptionCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="references">The shift reference rules.</param>
    public CreateShiftExceptionCommandValidator(HrReferences hr, ShiftReferences references)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CreateShiftExceptionCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "exception_date", command.ExceptionDate, Presence.Required);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 255);
        });
        this.CheckLookups<CreateShiftExceptionCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await hr.DepartmentAsync(failures, "department_id", command.DepartmentId, cancellationToken).ConfigureAwait(false);
            await references.ShiftTypeAsync(failures, "shift_type_id", command.ShiftTypeId, cancellationToken).ConfigureAwait(false);
        });
    }
}
