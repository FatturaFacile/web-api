// <copyright file="SurveyErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The failures of the customer satisfaction use cases.
/// </summary>
public static class SurveyErrors
{
    /// <summary>The rule does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException TemplateNotFound() =>
        new("survey_template_not_found", "Survey template not found.", parameters: null);

    /// <summary>The invitation does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException DispatchNotFound() =>
        new("survey_dispatch_not_found", "Survey dispatch not found.", parameters: null);

    /// <summary>The answer does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ResponseNotFound() =>
        new("survey_response_not_found", "Survey answer not found.", parameters: null);

    /// <summary>The recovery case does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CaseNotFound() =>
        new("survey_case_not_found", "Recovery case not found.", parameters: null);

    /// <summary>The answer has no voice note.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException VoiceNotFound() =>
        new("survey_voice_not_found", "Voice note not found.", parameters: null);

    /// <summary>The link does not name an invitation.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException LinkNotFound() => new(404, "survey_not_found", "This survey link is not valid.");

    /// <summary>The link is too old.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException LinkExpired() => new(410, "survey_expired", "This survey link has expired.");

    /// <summary>The invitation or its rule no longer accepts answers.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException NotAvailable() => new(410, "survey_not_available", "This survey is not available.");

    /// <summary>The score is outside the scale.</summary>
    /// <param name="minimum">The lowest score.</param>
    /// <param name="maximum">The highest score.</param>
    /// <returns>The exception.</returns>
    public static SurveyRuleException InvalidScore(int minimum, int maximum) => new(
        422,
        "invalid_score",
        "The score is outside the scale.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["min"] = minimum, ["max"] = maximum });

    /// <summary>A comment arrived before a score.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException ScoreRequired() => new(409, "score_required", "Give a score first, then add your comment.");

    /// <summary>A follow-up holds nothing.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException CommentRequired() => new(422, "comment_required", "Write a comment or record a voice note.");

    /// <summary>The rule does not accept voice notes, or not this file.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException VoiceNotAllowed() => new(422, "voice_not_allowed", "Voice comments are not enabled for this survey.");

    /// <summary>The case cannot move that way.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The exception.</returns>
    public static SurveyRuleException InvalidTransition(string from, string to) => new(
        409,
        "invalid_status_transition",
        "The case cannot move to this status.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>A final status lacks its reason.</summary>
    /// <returns>The exception.</returns>
    public static SurveyRuleException ResolutionRequired() =>
        new(422, "resolution_requires_root_cause", "Resolving or closing a case needs the root cause and the resolution summary.");
}
