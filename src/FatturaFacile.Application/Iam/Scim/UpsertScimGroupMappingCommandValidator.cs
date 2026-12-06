// <copyright file="UpsertScimGroupMappingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Validates <see cref="UpsertScimGroupMappingCommand"/>.
/// </summary>
public sealed class UpsertScimGroupMappingCommandValidator : AbstractValidator<UpsertScimGroupMappingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertScimGroupMappingCommandValidator"/> class.
    /// </summary>
    public UpsertScimGroupMappingCommandValidator()
    {
        _ = RuleFor(r => r.GroupName).NotEmpty().MaximumLength(255).OverridePropertyName("group_name");
        _ = RuleFor(r => r.Role)
            .NotEmpty()
            .Must(ProvisionableRoles.IsProvisionable)
            .WithMessage("The selected role is invalid.")
            .OverridePropertyName("role");
    }
}
