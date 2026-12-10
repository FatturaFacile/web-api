// <copyright file="ListApprovalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Approvals;

/// <summary>
/// Validates <see cref="ListApprovalsQuery"/>.
/// </summary>
public sealed class ListApprovalsQueryValidator : AbstractValidator<ListApprovalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListApprovalsQueryValidator"/> class.</summary>
    public ListApprovalsQueryValidator()
    {
        _ = RuleFor(q => q.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The page field must be at least 1.");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(1, GridRequest.MaxPerPage)
            .WithMessage("The per page field must be between 1 and 200.")
            .OverridePropertyName("per_page");
    }
}
