// <copyright file="UpdateWorkflowMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Rules of a changed matrix.</summary>
public sealed class UpdateWorkflowMatrixCommandValidator : AbstractValidator<UpdateWorkflowMatrixCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkflowMatrixCommandValidator"/> class.</summary>
    public UpdateWorkflowMatrixCommandValidator()
    {
        this.Check((command, failures) => WorkflowMatrixRules.Check(failures, command.Fields));
    }
}
