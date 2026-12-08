// <copyright file="ListSdiTransmissionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sdi;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Transmissions;

/// <summary>
/// Validates <see cref="ListSdiTransmissionsQuery"/>.
/// </summary>
public sealed class ListSdiTransmissionsQueryValidator : AbstractValidator<ListSdiTransmissionsQuery>
{
    private const int SearchMaxLength = 100;
    private const int MaxPerPage = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSdiTransmissionsQueryValidator"/> class.
    /// </summary>
    public ListSdiTransmissionsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(status => SdiInvoiceStatuses.Filterable.Contains(status, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(q => q.Status is not null)
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Search)
            .MaximumLength(SearchMaxLength)
            .WithMessage("The search field must not be greater than 100 characters.")
            .OverridePropertyName("search");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(1, MaxPerPage)
            .WithMessage("The per page field must be between 1 and 100.")
            .When(q => q.PerPage is not null)
            .OverridePropertyName("per_page");
    }
}
