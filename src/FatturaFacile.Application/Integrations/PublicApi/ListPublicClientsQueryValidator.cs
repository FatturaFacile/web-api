// <copyright file="ListPublicClientsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Validates <see cref="ListPublicClientsQuery"/>.</summary>
public sealed class ListPublicClientsQueryValidator : AbstractValidator<ListPublicClientsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPublicClientsQueryValidator"/> class.</summary>
    public ListPublicClientsQueryValidator()
    {
        _ = RuleFor(q => q.Search).Must(v => v is null || v.Length is >= 2 and <= 100)
            .WithMessage("The search field must be between 2 and 100 characters.").OverridePropertyName("search");
        _ = RuleFor(q => q.Page).Must(v => v is null or >= 1).WithMessage("The page field must be at least 1.").OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).Must(v => v is null or (>= 1 and <= 200))
            .WithMessage("The per page field must be between 1 and 200.").OverridePropertyName("per_page");
    }
}
