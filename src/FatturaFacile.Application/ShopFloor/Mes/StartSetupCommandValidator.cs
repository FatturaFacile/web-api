// <copyright file="StartSetupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="StartSetupCommand"/>.</summary>
public sealed class StartSetupCommandValidator : AbstractValidator<StartSetupCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartSetupCommandValidator"/> class.</summary>
    public StartSetupCommandValidator()
    {
        this.Check<StartSetupCommand>(MesCommandRules.Check);
    }
}
