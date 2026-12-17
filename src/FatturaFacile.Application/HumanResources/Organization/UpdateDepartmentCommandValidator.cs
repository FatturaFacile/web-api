// <copyright file="UpdateDepartmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Validates <see cref="UpdateDepartmentCommand"/>.</summary>
public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDepartmentCommandValidator"/> class.</summary>
    /// <param name="rules">The organisation rules.</param>
    public UpdateDepartmentCommandValidator(OrganizationRules rules)
    {
        this.Check<UpdateDepartmentCommand>((command, failures) => OrganizationRules.Check(failures, command, creating: false));
        this.CheckLookups<UpdateDepartmentCommand>((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
