// <copyright file="UpdateWorkflowNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Validates <see cref="UpdateWorkflowNodeCommand"/>.</summary>
public sealed class UpdateWorkflowNodeCommandValidator : AbstractValidator<UpdateWorkflowNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkflowNodeCommandValidator"/> class.</summary>
    public UpdateWorkflowNodeCommandValidator()
    {
        this.Check((command, failures) => WorkflowNodeRules.Check(failures, command, Presence.RequiredWhenSent, string.Empty, strictKey: true));
    }
}
