// <copyright file="CheckGovSodAssignmentQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="CheckGovSodAssignmentQuery"/>.</summary>
public sealed class CheckGovSodAssignmentQueryValidator : AbstractValidator<CheckGovSodAssignmentQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CheckGovSodAssignmentQueryValidator"/> class.</summary>
    public CheckGovSodAssignmentQueryValidator()
    {
        _ = RuleFor(c => c.Input.Role).NotEmpty().MaximumLength(50).OverridePropertyName("role");
        _ = RuleFor(c => c.Input.Permissions).Must(v => v is null || (v.Count <= 100 && v.All(p => !string.IsNullOrWhiteSpace(p) && p.Length <= GovSodRule.DutyMaxLength)))
            .WithMessage("Give at most 100 permissions of at most 120 characters.").OverridePropertyName("permissions");
    }
}
