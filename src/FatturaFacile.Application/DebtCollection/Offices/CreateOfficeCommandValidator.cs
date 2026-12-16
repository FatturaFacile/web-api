// <copyright file="CreateOfficeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Validates <see cref="CreateOfficeCommand"/>.</summary>
public sealed class CreateOfficeCommandValidator : AbstractValidator<CreateOfficeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOfficeCommandValidator"/> class.</summary>
    public CreateOfficeCommandValidator()
    {
        this.Check((command, failures) => OfficeRules.Check(failures, command));
    }
}
