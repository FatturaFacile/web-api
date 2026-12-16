// <copyright file="CreateScenarioCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Validates <see cref="CreateScenarioCommand"/>.</summary>
public sealed class CreateScenarioCommandValidator : AbstractValidator<CreateScenarioCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateScenarioCommandValidator"/> class.</summary>
    public CreateScenarioCommandValidator()
    {
        this.Check((command, failures) => ScenarioRules.Check(failures, command));
    }
}
