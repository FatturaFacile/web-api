// <copyright file="ResumePhaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="ResumePhaseCommand"/>.</summary>
public sealed class ResumePhaseCommandValidator : AbstractValidator<ResumePhaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResumePhaseCommandValidator"/> class.</summary>
    public ResumePhaseCommandValidator()
    {
        this.Check<ResumePhaseCommand>(MesCommandRules.Check);
    }
}
