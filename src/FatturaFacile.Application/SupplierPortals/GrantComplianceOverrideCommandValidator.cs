// <copyright file="GrantComplianceOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="GrantComplianceOverrideCommand"/>.</summary>
public sealed class GrantComplianceOverrideCommandValidator : AbstractValidator<GrantComplianceOverrideCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GrantComplianceOverrideCommandValidator"/> class.</summary>
    public GrantComplianceOverrideCommandValidator()
    {
        _ = RuleFor(c => c.Input).NotNull();
        _ = RuleFor(c => c.Input.SupplierId).NotEmpty().When(c => c.Input is not null);
        _ = RuleFor(c => c.Input.Scope).Must(v => v is not null && ComplianceScopes.All.Contains(v, StringComparer.Ordinal)).When(c => c.Input is not null);
        _ = RuleFor(c => c.Input.Reason).NotEmpty().Length(5, 2000).When(c => c.Input is not null);
        _ = RuleFor(c => c.Input.ExpiresAt).NotEmpty().When(c => c.Input is not null);
    }
}
