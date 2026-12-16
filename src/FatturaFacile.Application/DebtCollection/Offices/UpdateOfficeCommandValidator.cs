// <copyright file="UpdateOfficeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Validates <see cref="UpdateOfficeCommand"/>.</summary>
public sealed class UpdateOfficeCommandValidator : AbstractValidator<UpdateOfficeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOfficeCommandValidator"/> class.</summary>
    public UpdateOfficeCommandValidator()
    {
        this.Check((command, failures) => OfficeRules.Check(failures, command));
    }
}
