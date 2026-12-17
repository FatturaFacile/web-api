// <copyright file="UpdateControlPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Validates <see cref="UpdateControlPlanCommand"/>.</summary>
public sealed class UpdateControlPlanCommandValidator : AbstractValidator<UpdateControlPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateControlPlanCommandValidator"/> class.</summary>
    public UpdateControlPlanCommandValidator()
    {
        this.Check((command, failures) => ControlPlanRules.Check(failures, command, creating: false));
    }
}
