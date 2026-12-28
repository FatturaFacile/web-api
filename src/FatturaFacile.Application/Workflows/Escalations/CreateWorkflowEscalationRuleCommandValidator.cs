// <copyright file="CreateWorkflowEscalationRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Rules of <see cref="CreateWorkflowEscalationRuleCommand"/>.</summary>
public sealed class CreateWorkflowEscalationRuleCommandValidator : AbstractValidator<CreateWorkflowEscalationRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowEscalationRuleCommandValidator"/> class.</summary>
    public CreateWorkflowEscalationRuleCommandValidator()
    {
        this.Check((command, failures) => WorkflowEscalationRuleRules.Check(failures, command.Fields));
    }
}
