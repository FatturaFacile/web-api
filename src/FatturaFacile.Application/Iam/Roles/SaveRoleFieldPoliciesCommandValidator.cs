// <copyright file="SaveRoleFieldPoliciesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Validates <see cref="SaveRoleFieldPoliciesCommand"/>.</summary>
public sealed class SaveRoleFieldPoliciesCommandValidator : AbstractValidator<SaveRoleFieldPoliciesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveRoleFieldPoliciesCommandValidator"/> class.
    /// </summary>
    public SaveRoleFieldPoliciesCommandValidator()
    {
        _ = RuleFor(c => c.Input.Policies).NotNull().OverridePropertyName("policies");
        _ = RuleForEach(c => c.Input.Policies).Must(p =>
                p is { Resource.Length: > 0 and <= 80, Field.Length: > 0 and <= 80, Visibility: not null }
                && FieldVisibilities.All.Contains(p.Visibility, StringComparer.Ordinal)
                && (p.Kind is null || FieldVisibilities.Kinds.Contains(p.Kind, StringComparer.Ordinal)))
            .WithMessage("Give a resource, a field, the visibility visible, masked or hidden and, optionally, the kind amount or iban.")
            .OverridePropertyName("policies");
    }
}
