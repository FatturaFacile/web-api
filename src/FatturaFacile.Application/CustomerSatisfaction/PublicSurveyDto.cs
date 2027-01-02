// <copyright file="PublicSurveyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// What the public landing page shows.
/// </summary>
public sealed record PublicSurveyDto
{
    /// <summary>Gets the instrument.</summary>
    public required string SurveyType { get; init; }

    /// <summary>Gets the scale.</summary>
    public required SurveyScaleDto Scale { get; init; }

    /// <summary>Gets the locale.</summary>
    public required string Locale { get; init; }

    /// <summary>Gets a value indicating whether a score is recorded.</summary>
    public required bool Answered { get; init; }

    /// <summary>Gets the score.</summary>
    public int? Score { get; init; }

    /// <summary>Gets the band.</summary>
    public string? Band { get; init; }

    /// <summary>Gets the question of the band.</summary>
    public string? Prompt { get; init; }

    /// <summary>Gets every question.</summary>
    public required PublicSurveyPromptsDto Prompts { get; init; }

    /// <summary>Gets a value indicating whether voice notes are accepted.</summary>
    public required bool AllowVoiceComment { get; init; }

    /// <summary>Gets a value indicating whether a comment is recorded.</summary>
    public required bool HasComment { get; init; }

    /// <summary>Gets the largest voice note in kilobytes.</summary>
    public required int VoiceMaxKb { get; init; }
}
