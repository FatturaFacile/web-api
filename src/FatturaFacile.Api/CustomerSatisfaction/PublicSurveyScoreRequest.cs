// <copyright file="PublicSurveyScoreRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.CustomerSatisfaction;

/// <summary>
/// The score sent by the public page.
/// </summary>
public sealed record PublicSurveyScoreRequest
{
    /// <summary>Gets the score.</summary>
    [JsonPropertyName("score")]
    public int? Score { get; init; }

    /// <summary>Gets how the score arrived.</summary>
    [JsonPropertyName("submitted_via")]
    public string? SubmittedVia { get; init; }
}
