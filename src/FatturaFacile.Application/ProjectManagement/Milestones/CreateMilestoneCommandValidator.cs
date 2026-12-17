// <copyright file="CreateMilestoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Validates <see cref="CreateMilestoneCommand"/>.</summary>
public sealed class CreateMilestoneCommandValidator : AbstractValidator<CreateMilestoneCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateMilestoneCommandValidator"/> class.</summary>
    public CreateMilestoneCommandValidator()
    {
        this.Check((command, failures) => MilestoneRules.Check(failures, command, creating: true));
    }
}
