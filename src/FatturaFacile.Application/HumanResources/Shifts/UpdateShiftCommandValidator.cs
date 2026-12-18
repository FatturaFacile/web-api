// <copyright file="UpdateShiftCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="UpdateShiftCommand"/>.</summary>
public sealed class UpdateShiftCommandValidator : AbstractValidator<UpdateShiftCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateShiftCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="references">The shift reference rules.</param>
    public UpdateShiftCommandValidator(HrReferences hr, ShiftReferences references)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(references);
        this.Check<UpdateShiftCommand>((command, failures) => ShiftFieldRules.Check(failures, command));
        this.CheckLookups<UpdateShiftCommand>(async (command, failures, cancellationToken) =>
        {
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await references.ShiftTypeAsync(failures, "shift_type_id", command.ShiftTypeId, cancellationToken).ConfigureAwait(false);
        });
    }
}
