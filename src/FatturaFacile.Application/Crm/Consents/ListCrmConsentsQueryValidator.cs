// <copyright file="ListCrmConsentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>Validates <see cref="ListCrmConsentsQuery"/>.</summary>
public sealed class ListCrmConsentsQueryValidator : AbstractValidator<ListCrmConsentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCrmConsentsQueryValidator"/> class.</summary>
    public ListCrmConsentsQueryValidator()
    {
        _ = RuleFor(q => q.ContactId)
            .NotNull()
            .When(q => q.LeadId is null)
            .OverridePropertyName("contact_id")
            .WithMessage("Give a contact or a lead.");
    }
}
