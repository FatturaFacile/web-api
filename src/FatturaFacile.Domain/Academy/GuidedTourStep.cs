// <copyright file="GuidedTourStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// One step of a spotlight tour: the element to highlight and the instruction by locale.
/// </summary>
/// <param name="Route">The screen of the step.</param>
/// <param name="Selector">The element to highlight.</param>
/// <param name="Texts">The instruction by locale tag.</param>
/// <param name="Placement">Where the bubble is placed.</param>
public sealed record GuidedTourStep(string Route, string Selector, IReadOnlyDictionary<string, string> Texts, string Placement = "bottom")
{
    /// <summary>
    /// Gets the instruction in the locale, or in English, or an empty string.
    /// </summary>
    /// <param name="locale">The content locale.</param>
    /// <returns>The instruction.</returns>
    public string TextFor(string locale) =>
        Texts.TryGetValue(locale, out var text) || Texts.TryGetValue(AcademyLocales.English, out text) ? text : string.Empty;
}
