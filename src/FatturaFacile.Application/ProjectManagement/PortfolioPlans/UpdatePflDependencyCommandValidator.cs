// <copyright file="UpdatePflDependencyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="UpdatePflDependencyCommand"/>.</summary>
public sealed class UpdatePflDependencyCommandValidator : AbstractValidator<UpdatePflDependencyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePflDependencyCommandValidator"/> class.</summary>
    public UpdatePflDependencyCommandValidator()
    {
        this.Check((command, failures) => PflScheduleRules.CheckLink(failures, command.DependencyType, command.LagDays));
    }
}
