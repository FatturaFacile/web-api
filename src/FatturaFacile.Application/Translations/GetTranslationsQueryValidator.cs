// <copyright file="GetTranslationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation;

namespace FatturaFacile.Application.Translations;

/// <summary>
/// Validates <see cref="GetTranslationsQuery"/>.
/// </summary>
public sealed partial class GetTranslationsQueryValidator : AbstractValidator<GetTranslationsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetTranslationsQueryValidator"/> class.
    /// </summary>
    public GetTranslationsQueryValidator()
    {
        _ = RuleFor(q => q.Locale).NotEmpty().Must(locale => LocaleCode.TryParse(locale, out _));
        _ = RuleFor(q => q.Group).MaximumLength(100).Matches(GroupPattern).When(q => q.Group is not null);
    }

    [GeneratedRegex("^[a-z0-9_.-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex GroupPattern { get; }
}
