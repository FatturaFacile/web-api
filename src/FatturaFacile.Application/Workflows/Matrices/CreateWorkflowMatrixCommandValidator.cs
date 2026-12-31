// <copyright file="CreateWorkflowMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Rules of a new matrix.</summary>
public sealed class CreateWorkflowMatrixCommandValidator : AbstractValidator<CreateWorkflowMatrixCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowMatrixCommandValidator"/> class.</summary>
    public CreateWorkflowMatrixCommandValidator()
    {
        this.Check((command, failures) => WorkflowMatrixRules.Check(failures, command.Fields));
    }
}
