// <copyright file="LinkGuardianCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Validates <see cref="LinkGuardianCommand"/>.</summary>
public sealed class LinkGuardianCommandValidator : AbstractValidator<LinkGuardianCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkGuardianCommandValidator"/> class.</summary>
    public LinkGuardianCommandValidator()
    {
        _ = RuleFor(x => x.Fields.ContactId).Must(AssociationInput.IsOptionalId).OverridePropertyName("contact_id");
        _ = RuleFor(x => x.Fields.FirstName).NotEmpty().When(x => string.IsNullOrWhiteSpace(x.Fields.ContactId)).OverridePropertyName("first_name");
        _ = RuleFor(x => x.Fields.LastName).NotEmpty().When(x => string.IsNullOrWhiteSpace(x.Fields.ContactId)).OverridePropertyName("last_name");
        _ = RuleFor(x => x.Fields.FirstName).MaximumLength(255).OverridePropertyName("first_name");
        _ = RuleFor(x => x.Fields.LastName).MaximumLength(255).OverridePropertyName("last_name");
        _ = RuleFor(x => x.Fields.Email).EmailAddress().MaximumLength(255).When(x => !string.IsNullOrEmpty(x.Fields.Email)).OverridePropertyName("email");
        _ = RuleFor(x => x.Fields.Phone).MaximumLength(50).OverridePropertyName("phone");
        _ = RuleFor(x => x.Fields.Relationship).MaximumLength(50).OverridePropertyName("relationship");
        _ = RuleFor(x => x.Fields.ValidFrom).Must(AssociationInput.IsOptionalDay).OverridePropertyName("valid_from");
        _ = RuleFor(x => x.Fields.ValidTo).Must(AssociationInput.IsOptionalDay).OverridePropertyName("valid_to");
    }
}
