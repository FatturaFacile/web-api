// <copyright file="SavePermitProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Validates <see cref="SavePermitProfileCommand"/>.</summary>
public sealed class SavePermitProfileCommandValidator : AbstractValidator<SavePermitProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePermitProfileCommandValidator"/> class.</summary>
    public SavePermitProfileCommandValidator()
    {
        this.Check<SavePermitProfileCommand>((command, failures) => PermitProfileValidation.Check(failures, command));
    }
}
