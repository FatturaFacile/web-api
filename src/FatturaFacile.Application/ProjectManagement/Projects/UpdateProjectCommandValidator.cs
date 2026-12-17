// <copyright file="UpdateProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Validates <see cref="UpdateProjectCommand"/>.</summary>
public sealed class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateProjectCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public UpdateProjectCommandValidator(ProjectRules rules)
    {
        this.Check((command, failures) =>
        {
            ProjectRules.Check(failures, command, creating: false);
            ContractRules.Amount(failures, "progress_percentage", command.ProgressPercentage, Presence.RequiredWhenSent, 0m, 100m);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckManagerAsync(failures, command.ProjectManagerUserId.Value, cancellationToken));
    }
}
