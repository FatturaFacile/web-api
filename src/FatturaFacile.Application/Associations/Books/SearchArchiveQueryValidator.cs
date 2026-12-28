// <copyright file="SearchArchiveQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Validates <see cref="SearchArchiveQuery"/>.</summary>
public sealed class SearchArchiveQueryValidator : AbstractValidator<SearchArchiveQuery>
{
    private static readonly string[] Bodies = ["assembly", "board", "other"];

    /// <summary>Initializes a new instance of the <see cref="SearchArchiveQueryValidator"/> class.</summary>
    public SearchArchiveQueryValidator()
    {
        _ = RuleFor(x => x.Text).MaximumLength(200).OverridePropertyName("q");
        _ = RuleFor(x => x.Body)
            .Must(body => Bodies.Contains(body, StringComparer.Ordinal))
            .When(x => !string.IsNullOrEmpty(x.Body))
            .OverridePropertyName("body");
    }
}
