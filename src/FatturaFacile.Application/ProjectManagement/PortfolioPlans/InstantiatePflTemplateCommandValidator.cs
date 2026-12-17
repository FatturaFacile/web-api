// <copyright file="InstantiatePflTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="InstantiatePflTemplateCommand"/>.</summary>
public sealed class InstantiatePflTemplateCommandValidator : AbstractValidator<InstantiatePflTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InstantiatePflTemplateCommandValidator"/> class.</summary>
    /// <param name="rules">The portfolio rules.</param>
    public InstantiatePflTemplateCommandValidator(PflProjectRules rules)
    {
        this.Check((command, failures) => PflProjectRules.Check(failures, command, Presence.Required, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, ownId: null, cancellationToken));
    }
}
