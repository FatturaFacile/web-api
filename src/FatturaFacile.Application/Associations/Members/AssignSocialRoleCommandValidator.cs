// <copyright file="AssignSocialRoleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Validates <see cref="AssignSocialRoleCommand"/>.</summary>
public sealed class AssignSocialRoleCommandValidator : AbstractValidator<AssignSocialRoleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignSocialRoleCommandValidator"/> class.</summary>
    public AssignSocialRoleCommandValidator()
    {
        _ = RuleFor(x => x.Fields.SocialRoleId).Must(value => AssociationInput.Id(value) is not null).WithMessage("An office is required.").OverridePropertyName("social_role_id");
        _ = RuleFor(x => x.Fields.ValidFrom).Must(value => AssociationInput.Day(value) is not null).WithMessage("A date is required.").OverridePropertyName("valid_from");
        _ = RuleFor(x => x.Fields.ValidTo).Must(AssociationInput.IsOptionalDay).OverridePropertyName("valid_to");
        _ = RuleFor(x => x.Fields)
            .Must(f => AssociationInput.Day(f.ValidTo) is not { } to || AssociationInput.Day(f.ValidFrom) is not { } from || to >= from)
            .WithMessage("The last day cannot precede the first one.")
            .OverridePropertyName("valid_to");
        _ = RuleFor(x => x.Fields.Notes).MaximumLength(500).OverridePropertyName("notes");
    }
}
