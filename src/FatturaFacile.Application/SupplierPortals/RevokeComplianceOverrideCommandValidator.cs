// <copyright file="RevokeComplianceOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RevokeComplianceOverrideCommand"/>.</summary>
public sealed class RevokeComplianceOverrideCommandValidator : AbstractValidator<RevokeComplianceOverrideCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RevokeComplianceOverrideCommandValidator"/> class.</summary>
    public RevokeComplianceOverrideCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty();
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
    }
}
