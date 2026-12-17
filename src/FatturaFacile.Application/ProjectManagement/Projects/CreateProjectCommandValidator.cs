// <copyright file="CreateProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Validates <see cref="CreateProjectCommand"/>.</summary>
public sealed class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateProjectCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public CreateProjectCommandValidator(ProjectRules rules)
    {
        this.Check((command, failures) =>
        {
            ProjectRules.Check(failures, command, creating: true);
            ProjectRules.CheckCreation(failures, command);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckCreationReferencesAsync(failures, command, cancellationToken));
    }
}
