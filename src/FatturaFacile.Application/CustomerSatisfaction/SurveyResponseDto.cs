// <copyright file="SurveyResponseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// An answer.
/// </summary>
public sealed record SurveyResponseDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the invitation.</summary>
    public required Guid SurveyDispatchId { get; init; }

    /// <summary>Gets the rule.</summary>
    public required Guid SurveyTemplateId { get; init; }

    /// <summary>Gets the code of the rule.</summary>
    public string? TemplateCode { get; init; }

    /// <summary>Gets the customer.</summary>
    public required Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the instrument.</summary>
    public required string SurveyType { get; init; }

    /// <summary>Gets the score.</summary>
    public required int Score { get; init; }

    /// <summary>Gets the band.</summary>
    public required string NormalizedBand { get; init; }

    /// <summary>Gets a value indicating whether it is a detractor.</summary>
    public required bool IsDetractor { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? CommentText { get; init; }

    /// <summary>Gets a value indicating whether there is a voice note.</summary>
    public required bool HasVoice { get; init; }

    /// <summary>Gets the length of the voice note.</summary>
    public int? VoiceDurationSeconds { get; init; }

    /// <summary>Gets the transcript.</summary>
    public string? VoiceTranscript { get; init; }

    /// <summary>Gets the sentiment.</summary>
    public decimal? SentimentScore { get; init; }

    /// <summary>Gets the sentiment label.</summary>
    public string? SentimentLabel { get; init; }

    /// <summary>Gets the themes.</summary>
    public required IReadOnlyList<string> SentimentTopics { get; init; }

    /// <summary>Gets the department.</summary>
    public string? DepartmentCode { get; init; }

    /// <summary>Gets the technician.</summary>
    public Guid? TechnicianId { get; init; }

    /// <summary>Gets the product line.</summary>
    public string? ProductLineCode { get; init; }

    /// <summary>Gets the branch.</summary>
    public string? BranchCode { get; init; }

    /// <summary>Gets how it arrived.</summary>
    public required string SubmittedVia { get; init; }

    /// <summary>Gets the locale.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets when the score was recorded.</summary>
    public required DateTime InitialClickedAt { get; init; }

    /// <summary>Gets when the comment was changed.</summary>
    public DateTime? CommentUpdatedAt { get; init; }

    /// <summary>Gets the recovery case.</summary>
    public Guid? RecoveryCaseId { get; init; }
}
