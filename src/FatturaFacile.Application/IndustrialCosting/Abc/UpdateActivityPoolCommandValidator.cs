// <copyright file="UpdateActivityPoolCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Validates <see cref="UpdateActivityPoolCommand"/>.</summary>
public sealed class UpdateActivityPoolCommandValidator : AbstractValidator<UpdateActivityPoolCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateActivityPoolCommandValidator"/> class.</summary>
    public UpdateActivityPoolCommandValidator()
    {
        this.Check((command, failures) => ActivityPoolRules.Check(failures, command, creating: false));
    }
}
