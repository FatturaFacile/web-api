// <copyright file="CreateShiftTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="CreateShiftTypeCommand"/>.</summary>
public sealed class CreateShiftTypeCommandValidator : AbstractValidator<CreateShiftTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateShiftTypeCommandValidator"/> class.</summary>
    public CreateShiftTypeCommandValidator()
    {
        this.Check<CreateShiftTypeCommand>((command, failures) => ShiftValidation.Check(failures, command));
    }
}
