// <copyright file="CreateWorkflowNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Validates <see cref="CreateWorkflowNodeCommand"/>.</summary>
public sealed class CreateWorkflowNodeCommandValidator : AbstractValidator<CreateWorkflowNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowNodeCommandValidator"/> class.</summary>
    public CreateWorkflowNodeCommandValidator()
    {
        this.Check((command, failures) => WorkflowNodeRules.Check(failures, command, Presence.Required, string.Empty, strictKey: true));
    }
}
