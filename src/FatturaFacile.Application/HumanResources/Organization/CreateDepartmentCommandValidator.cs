// <copyright file="CreateDepartmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Validates <see cref="CreateDepartmentCommand"/>.</summary>
public sealed class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDepartmentCommandValidator"/> class.</summary>
    /// <param name="rules">The organisation rules.</param>
    public CreateDepartmentCommandValidator(OrganizationRules rules)
    {
        this.Check<CreateDepartmentCommand>((command, failures) => OrganizationRules.Check(failures, command, creating: true));
        this.CheckLookups<CreateDepartmentCommand>((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
