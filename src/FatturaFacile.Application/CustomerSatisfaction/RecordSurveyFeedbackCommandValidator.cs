// <copyright file="RecordSurveyFeedbackCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FluentValidation;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The rules of a public follow-up.
/// </summary>
public sealed class RecordSurveyFeedbackCommandValidator : AbstractValidator<RecordSurveyFeedbackCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordSurveyFeedbackCommandValidator"/> class.</summary>
    public RecordSurveyFeedbackCommandValidator()
    {
        _ = RuleFor(c => c.CommentText).MaximumLength(SurveyResponse.CommentMaxLength).OverridePropertyName("comment_text");
        _ = RuleFor(c => c.VoiceDurationSeconds).InclusiveBetween(1, 900).OverridePropertyName("voice_duration_seconds");
        _ = RuleFor(c => c.VoiceTranscript).MaximumLength(SurveyResponse.TranscriptMaxLength).OverridePropertyName("voice_transcript");
    }
}
