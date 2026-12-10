// <copyright file="ListAdminTenantsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="ListAdminTenantsQuery"/>.
/// </summary>
public sealed class ListAdminTenantsQueryValidator : AbstractValidator<ListAdminTenantsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListAdminTenantsQueryValidator"/> class.
    /// </summary>
    public ListAdminTenantsQueryValidator()
    {
        _ = RuleFor(q => q.Search)
            .MaximumLength(100).WithMessage("The search field must not be greater than 100 characters.")
            .OverridePropertyName("search");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(1, 100).WithMessage("The per page field must be between 1 and 100.")
            .When(q => q.PerPage is not null)
            .OverridePropertyName("per_page");
    }
}
