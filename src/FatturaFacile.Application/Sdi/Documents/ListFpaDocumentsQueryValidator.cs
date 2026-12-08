// <copyright file="ListFpaDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sdi;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Validates <see cref="ListFpaDocumentsQuery"/>.
/// </summary>
public sealed class ListFpaDocumentsQueryValidator : AbstractValidator<ListFpaDocumentsQuery>
{
    private const int StatusMaxLength = 30;
    private const int MaxPerPage = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListFpaDocumentsQueryValidator"/> class.
    /// </summary>
    public ListFpaDocumentsQueryValidator()
    {
        _ = RuleFor(q => q.Direction)
            .Must(value => FpaDirections.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected direction is invalid.")
            .When(q => q.Direction is not null)
            .OverridePropertyName("direction");
        _ = RuleFor(q => q.Status)
            .MaximumLength(StatusMaxLength)
            .WithMessage("The status field must not be greater than 30 characters.")
            .OverridePropertyName("status");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(1, MaxPerPage)
            .WithMessage("The per page field must be between 1 and 100.")
            .When(q => q.PerPage is not null)
            .OverridePropertyName("per_page");
    }
}
