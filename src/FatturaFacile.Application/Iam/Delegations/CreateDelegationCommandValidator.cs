// <copyright file="CreateDelegationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Validates <see cref="CreateDelegationCommand"/>.
/// </summary>
public sealed class CreateDelegationCommandValidator : AbstractValidator<CreateDelegationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDelegationCommandValidator"/> class.
    /// </summary>
    public CreateDelegationCommandValidator()
    {
        _ = RuleFor(r => r.DelegateId).NotNull().OverridePropertyName("delegate_id");
        _ = RuleFor(r => r.StartsAt).NotNull().OverridePropertyName("starts_at");
        _ = RuleFor(r => r.EndsAt).NotNull().OverridePropertyName("ends_at");
        _ = RuleFor(r => r.EndsAt)
            .GreaterThan(r => r.StartsAt!.Value)
            .When(r => r.StartsAt is not null && r.EndsAt is not null)
            .WithMessage("The ends at field must be a date after starts at.")
            .OverridePropertyName("ends_at");
        _ = RuleFor(r => r.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
