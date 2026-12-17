// <copyright file="UpdateWbsDependencyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Validates <see cref="UpdateWbsDependencyCommand"/>.</summary>
public sealed class UpdateWbsDependencyCommandValidator : AbstractValidator<UpdateWbsDependencyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWbsDependencyCommandValidator"/> class.</summary>
    public UpdateWbsDependencyCommandValidator()
    {
        this.Check((command, failures) => WbsDependencyRules.Check(failures, command.DependencyType, command.LagDays));
    }
}
