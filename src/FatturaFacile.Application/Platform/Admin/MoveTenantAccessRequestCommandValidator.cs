// <copyright file="MoveTenantAccessRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="MoveTenantAccessRequestCommand"/>.
/// </summary>
public sealed class MoveTenantAccessRequestCommandValidator : AbstractValidator<MoveTenantAccessRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MoveTenantAccessRequestCommandValidator"/> class.
    /// </summary>
    public MoveTenantAccessRequestCommandValidator()
    {
        _ = RuleFor(c => c.TenantId)
            .NotNull().WithMessage("The tenant id field is required.")
            .OverridePropertyName("tenant_id");
        _ = RuleFor(c => c.Role)
            .Must(role => AdminAccessCatalog.Roles.Contains(role, StringComparer.Ordinal))
            .WithMessage("The selected role is invalid.")
            .When(c => c.Role is not null)
            .OverridePropertyName("role");
    }
}
