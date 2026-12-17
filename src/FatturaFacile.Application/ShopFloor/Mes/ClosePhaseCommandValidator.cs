// <copyright file="ClosePhaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="ClosePhaseCommand"/>.</summary>
public sealed class ClosePhaseCommandValidator : AbstractValidator<ClosePhaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ClosePhaseCommandValidator"/> class.</summary>
    public ClosePhaseCommandValidator()
    {
        this.Check<ClosePhaseCommand>(MesCommandRules.Check);
    }
}
