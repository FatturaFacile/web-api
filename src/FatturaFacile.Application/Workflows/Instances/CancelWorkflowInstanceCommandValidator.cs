// <copyright file="CancelWorkflowInstanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules of a cancellation.</summary>
public sealed class CancelWorkflowInstanceCommandValidator : AbstractValidator<CancelWorkflowInstanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelWorkflowInstanceCommandValidator"/> class.</summary>
    public CancelWorkflowInstanceCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(2000).OverridePropertyName("reason");
    }
}
