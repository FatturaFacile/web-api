// <copyright file="CreatePflProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="CreatePflProjectCommand"/>.</summary>
public sealed class CreatePflProjectCommandValidator : AbstractValidator<CreatePflProjectCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePflProjectCommandValidator"/> class.</summary>
    /// <param name="rules">The portfolio rules.</param>
    public CreatePflProjectCommandValidator(PflProjectRules rules)
    {
        this.Check((command, failures) => PflProjectRules.Check(failures, command, Presence.Required, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, ownId: null, cancellationToken));
    }
}
