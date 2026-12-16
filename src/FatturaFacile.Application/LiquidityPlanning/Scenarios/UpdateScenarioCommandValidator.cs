// <copyright file="UpdateScenarioCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Validates <see cref="UpdateScenarioCommand"/>.</summary>
public sealed class UpdateScenarioCommandValidator : AbstractValidator<UpdateScenarioCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateScenarioCommandValidator"/> class.</summary>
    public UpdateScenarioCommandValidator()
    {
        this.Check((command, failures) => ScenarioRules.Check(failures, command));
    }
}
