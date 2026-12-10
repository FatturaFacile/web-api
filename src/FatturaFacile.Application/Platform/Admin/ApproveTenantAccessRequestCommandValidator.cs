// <copyright file="ApproveTenantAccessRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="ApproveTenantAccessRequestCommand"/>.
/// </summary>
public sealed class ApproveTenantAccessRequestCommandValidator : AbstractValidator<ApproveTenantAccessRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveTenantAccessRequestCommandValidator"/> class.
    /// </summary>
    public ApproveTenantAccessRequestCommandValidator()
    {
        _ = RuleFor(c => c.Role)
            .Must(role => AdminAccessCatalog.Roles.Contains(role, StringComparer.Ordinal))
            .WithMessage("The selected role is invalid.")
            .When(c => c.Role is not null)
            .OverridePropertyName("role");
        _ = RuleFor(c => c.TenantId.HasValue)
            .Must(sent => !sent)
            .WithMessage("The tenant id field is prohibited.")
            .OverridePropertyName("tenant_id");
    }
}
