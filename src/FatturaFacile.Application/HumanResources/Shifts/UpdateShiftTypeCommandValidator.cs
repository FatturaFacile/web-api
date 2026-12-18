// <copyright file="UpdateShiftTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="UpdateShiftTypeCommand"/>.</summary>
public sealed class UpdateShiftTypeCommandValidator : AbstractValidator<UpdateShiftTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateShiftTypeCommandValidator"/> class.</summary>
    public UpdateShiftTypeCommandValidator()
    {
        this.Check<UpdateShiftTypeCommand>((command, failures) => ShiftValidation.Check(failures, command));
    }
}
