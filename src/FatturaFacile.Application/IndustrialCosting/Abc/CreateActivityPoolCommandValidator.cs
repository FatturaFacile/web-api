// <copyright file="CreateActivityPoolCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Validates <see cref="CreateActivityPoolCommand"/>.</summary>
public sealed class CreateActivityPoolCommandValidator : AbstractValidator<CreateActivityPoolCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateActivityPoolCommandValidator"/> class.</summary>
    public CreateActivityPoolCommandValidator()
    {
        this.Check((command, failures) => ActivityPoolRules.Check(failures, command, creating: true));
    }
}
