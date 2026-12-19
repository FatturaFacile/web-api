// <copyright file="JobOpeningCompleteness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Checks that every language an opening is published in has a title and a description.</summary>
public static class JobOpeningCompleteness
{
    /// <summary>Lists what is missing from the texts of an opening.</summary>
    /// <param name="opening">The opening.</param>
    /// <returns>The failures; empty when the opening is complete.</returns>
    public static IReadOnlyList<ValidationFailure> Failures(JobOpening opening)
    {
        ArgumentNullException.ThrowIfNull(opening);
        var languages = JobOpeningTexts.Languages(opening.PublishedLanguages);
        var translations = JobOpeningTexts.Translations(opening.Translations);
        var failures = new List<ValidationFailure>();
        foreach (var locale in languages)
        {
            foreach (var field in new[] { "title", "description" })
            {
                if (!JobOpeningTexts.IsWritten(translations, locale, field))
                {
                    failures.Add(new ValidationFailure($"translations.{locale}.{field}", $"The {field} is required for the published language {locale}."));
                }
            }
        }

        if (languages.Count == 0)
        {
            failures.Add(new ValidationFailure("published_languages", "At least one publication language is required."));
        }

        return failures;
    }
}
