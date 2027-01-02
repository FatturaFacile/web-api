// <copyright file="SurveyScoring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// What a score means: NPS promoters 9-10, passives 7-8; CSAT satisfied 4-5, neutral 3; CES satisfied 1-3, neutral 4.
/// </summary>
public static class SurveyScoring
{
    /// <summary>The band of a score.</summary>
    /// <param name="surveyType">The instrument.</param>
    /// <param name="score">The score.</param>
    /// <returns>The band code.</returns>
    public static string Band(string surveyType, int score) => surveyType switch
    {
        SurveyVocabulary.Csat => score switch { >= 4 => "satisfied", 3 => "neutral", _ => "dissatisfied" },
        SurveyVocabulary.Ces => score switch { <= 3 => "satisfied", 4 => "neutral", _ => "dissatisfied" },
        _ => score switch { >= 9 => "promoter", >= 7 => "passive", _ => "detractor" },
    };

    /// <summary>The follow-up question of a band.</summary>
    /// <param name="band">The band.</param>
    /// <returns>"high", "mid" or "low".</returns>
    public static string PromptKey(string band) => band switch
    {
        "promoter" or "satisfied" => "high",
        "passive" or "neutral" => "mid",
        _ => "low",
    };

    /// <summary>Whether a score opens a recovery case; on CES a high effort is the bad answer.</summary>
    /// <param name="surveyType">The instrument.</param>
    /// <param name="score">The score.</param>
    /// <param name="threshold">The threshold in force.</param>
    /// <returns>True for a detractor.</returns>
    public static bool IsDetractor(string surveyType, int score, int threshold) =>
        string.Equals(surveyType, SurveyVocabulary.Ces, StringComparison.Ordinal) ? score >= threshold : score <= threshold;

    /// <summary>Whether a detractor is at the worst end of the scale (NPS 0-3, CSAT 1, CES 7).</summary>
    /// <param name="surveyType">The instrument.</param>
    /// <param name="score">The score.</param>
    /// <returns>True when urgent.</returns>
    public static bool IsUrgent(string surveyType, int score) => surveyType switch
    {
        SurveyVocabulary.Csat => score <= 1,
        SurveyVocabulary.Ces => score >= 7,
        _ => score <= 3,
    };
}
