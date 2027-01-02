// <copyright file="RecordSurveyFeedbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Adds the comment or voice note to the answer of a public link.
/// </summary>
public sealed record RecordSurveyFeedbackCommand : IRequest<SurveyResponseDto>
{
    /// <summary>Gets the token.</summary>
    public required string Token { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? CommentText { get; init; }

    /// <summary>Gets the audio.</summary>
    public ReadOnlyMemory<byte>? Voice { get; init; }

    /// <summary>Gets the content type of the audio.</summary>
    public string? VoiceContentType { get; init; }

    /// <summary>Gets the length of the audio.</summary>
    public int? VoiceDurationSeconds { get; init; }

    /// <summary>Gets the transcript produced by the browser.</summary>
    public string? VoiceTranscript { get; init; }
}
