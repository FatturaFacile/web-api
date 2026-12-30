// <copyright file="LinkEntityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Validates <see cref="LinkEntityCommand"/>.</summary>
public sealed class LinkEntityCommandValidator : AbstractValidator<LinkEntityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkEntityCommandValidator"/> class.</summary>
    public LinkEntityCommandValidator()
    {
        _ = RuleFor(c => c.EntityType)
            .Must(v => v is not null && CertifiedMailVocabulary.EntityTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected entity type is invalid.").OverridePropertyName("entity_type");
        _ = RuleFor(c => c.EntityId.HasValue).Equal(toCompare: true).WithMessage("The entity id field must be present.").OverridePropertyName("entity_id");
    }
}
