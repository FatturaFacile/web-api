// <copyright file="SurveyScale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The scale of an instrument: NPS 0-10 (0-6 detractors), CSAT 1-5 (1-2), CES 1-7 (5-7, a high effort is the bad answer).
/// </summary>
/// <param name="Min">The lowest score.</param>
/// <param name="Max">The highest score.</param>
/// <param name="DetractorThreshold">The default score that opens a recovery case.</param>
public sealed record SurveyScale(int Min, int Max, int DetractorThreshold)
{
    /// <summary>The scale of an instrument.</summary>
    /// <param name="surveyType">The instrument.</param>
    /// <returns>The scale; the NPS one for an unknown code.</returns>
    public static SurveyScale For(string surveyType) => surveyType switch
    {
        SurveyVocabulary.Csat => new(1, 5, 2),
        SurveyVocabulary.Ces => new(1, 7, 5),
        _ => new(0, 10, 6),
    };
}
