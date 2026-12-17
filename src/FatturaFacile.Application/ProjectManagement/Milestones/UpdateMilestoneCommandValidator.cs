// <copyright file="UpdateMilestoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Validates <see cref="UpdateMilestoneCommand"/>.</summary>
public sealed class UpdateMilestoneCommandValidator : AbstractValidator<UpdateMilestoneCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMilestoneCommandValidator"/> class.</summary>
    public UpdateMilestoneCommandValidator()
    {
        this.Check((command, failures) => MilestoneRules.Check(failures, command, creating: false));
    }
}
