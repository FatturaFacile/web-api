// <copyright file="CreateShiftCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="CreateShiftCommand"/>.</summary>
public sealed class CreateShiftCommandValidator : AbstractValidator<CreateShiftCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateShiftCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="references">The shift reference rules.</param>
    public CreateShiftCommandValidator(HrReferences hr, ShiftReferences references)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CreateShiftCommand>((command, failures) => ShiftFieldRules.Check(failures, command));
        this.CheckLookups<CreateShiftCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await references.ShiftTypeAsync(failures, "shift_type_id", command.ShiftTypeId, cancellationToken).ConfigureAwait(false);
        });
    }
}
