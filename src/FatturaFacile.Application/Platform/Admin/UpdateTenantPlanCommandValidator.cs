// <copyright file="UpdateTenantPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="UpdateTenantPlanCommand"/>.
/// </summary>
public sealed class UpdateTenantPlanCommandValidator : AbstractValidator<UpdateTenantPlanCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTenantPlanCommandValidator"/> class.
    /// </summary>
    public UpdateTenantPlanCommandValidator()
    {
        _ = RuleFor(c => c.PlanCode.Value)
            .Must(code => code is not null && AdminAccessCatalog.PlanCodes.Contains(code, StringComparer.Ordinal))
            .WithMessage("The selected plan code is invalid.")
            .When(c => c.PlanCode.HasValue)
            .OverridePropertyName("plan_code");
        _ = RuleFor(c => c.MaxUsers.Value!.Value)
            .InclusiveBetween(1, 1_000_000)
            .WithMessage("The max users field must be between 1 and 1000000.")
            .When(c => c.MaxUsers.HasValue && c.MaxUsers.Value is not null)
            .OverridePropertyName("max_users");
        _ = RuleFor(c => c.MaxCustomRoles.Value!.Value)
            .InclusiveBetween(0, 100_000)
            .WithMessage("The max custom roles field must be between 0 and 100000.")
            .When(c => c.MaxCustomRoles.HasValue && c.MaxCustomRoles.Value is not null)
            .OverridePropertyName("max_custom_roles");
    }
}
