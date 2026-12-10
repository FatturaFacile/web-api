// <copyright file="RejectTenantAccessRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="RejectTenantAccessRequestCommand"/>.
/// </summary>
public sealed class RejectTenantAccessRequestCommandValidator : AbstractValidator<RejectTenantAccessRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectTenantAccessRequestCommandValidator"/> class.
    /// </summary>
    public RejectTenantAccessRequestCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .MaximumLength(500).WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");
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
