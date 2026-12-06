// <copyright file="ScimUserDraftValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The validation rules of the attributes of a provisioned user, shared by the create and replace commands.
/// </summary>
public static class ScimUserDraftValidator
{
    /// <summary>
    /// Adds the rules to a validator.
    /// </summary>
    /// <typeparam name="T">The validated command.</typeparam>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="draft">Selects the attributes from the command.</param>
    public static void AddRules<T>(AbstractValidator<T> validator, Func<T, ScimUserDraft> draft)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(draft);
        _ = validator.RuleFor(r => draft(r).UserName).NotEmpty().EmailAddress().MaximumLength(255).OverridePropertyName("userName");
        _ = validator.RuleFor(r => draft(r).Email).EmailAddress().MaximumLength(255).When(r => !string.IsNullOrEmpty(draft(r).Email)).OverridePropertyName("emails");
        _ = validator.RuleFor(r => draft(r).DisplayName).MaximumLength(250).OverridePropertyName("displayName");
        _ = validator.RuleFor(r => draft(r).Role)
            .Must(ProvisionableRoles.IsProvisionable)
            .When(r => draft(r).Role is not null)
            .WithMessage("The selected role is invalid.")
            .OverridePropertyName("role");
    }
}
