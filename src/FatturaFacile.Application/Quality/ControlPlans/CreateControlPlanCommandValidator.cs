// <copyright file="CreateControlPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Validates <see cref="CreateControlPlanCommand"/>.</summary>
public sealed class CreateControlPlanCommandValidator : AbstractValidator<CreateControlPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateControlPlanCommandValidator"/> class.</summary>
    public CreateControlPlanCommandValidator()
    {
        this.Check((command, failures) => ControlPlanRules.Check(failures, command, creating: true));
    }
}
