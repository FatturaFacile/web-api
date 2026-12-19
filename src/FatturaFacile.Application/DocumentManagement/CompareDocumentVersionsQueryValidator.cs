// <copyright file="CompareDocumentVersionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks <see cref="CompareDocumentVersionsQuery"/>.</summary>
public sealed class CompareDocumentVersionsQueryValidator : AbstractValidator<CompareDocumentVersionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CompareDocumentVersionsQueryValidator"/> class.</summary>
    public CompareDocumentVersionsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            Check(query.From, "from", context);
            Check(query.To, "to", context);
        });
    }

    private static void Check(int? value, string field, FluentValidation.ValidationContext<CompareDocumentVersionsQuery> context)
    {
        if (value is null)
        {
            context.AddFailure(field, $"The {field} field is required.");
        }
        else if (value < 1)
        {
            context.AddFailure(field, $"The {field} field must be at least 1.");
        }
    }
}
