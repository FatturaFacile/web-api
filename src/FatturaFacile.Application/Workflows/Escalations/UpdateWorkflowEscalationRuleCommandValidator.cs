// <copyright file="UpdateWorkflowEscalationRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Rules of <see cref="UpdateWorkflowEscalationRuleCommand"/>.</summary>
public sealed class UpdateWorkflowEscalationRuleCommandValidator : AbstractValidator<UpdateWorkflowEscalationRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkflowEscalationRuleCommandValidator"/> class.</summary>
    public UpdateWorkflowEscalationRuleCommandValidator()
    {
        this.Check((command, failures) => WorkflowEscalationRuleRules.Check(failures, command.Fields));
    }
}
