// <copyright file="CreatePositionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Validates <see cref="CreatePositionCommand"/>.</summary>
public sealed class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePositionCommandValidator"/> class.</summary>
    /// <param name="rules">The organisation rules.</param>
    public CreatePositionCommandValidator(OrganizationRules rules)
    {
        this.Check<CreatePositionCommand>((command, failures) => OrganizationRules.Check(failures, command, creating: true));
        this.CheckLookups<CreatePositionCommand>((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
