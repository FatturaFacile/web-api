// <copyright file="UpdatePositionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Validates <see cref="UpdatePositionCommand"/>.</summary>
public sealed class UpdatePositionCommandValidator : AbstractValidator<UpdatePositionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePositionCommandValidator"/> class.</summary>
    /// <param name="rules">The organisation rules.</param>
    public UpdatePositionCommandValidator(OrganizationRules rules)
    {
        this.Check<UpdatePositionCommand>((command, failures) => OrganizationRules.Check(failures, command, creating: false));
        this.CheckLookups<UpdatePositionCommand>((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
