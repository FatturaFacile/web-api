// <copyright file="SurveyResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The answer to an invitation: the score of the first click, then the optional comment or voice note with its sentiment, and the
/// dimensions used by the breakdowns.
/// </summary>
public sealed class SurveyResponse : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest comment.</summary>
    public const int CommentMaxLength = 4000;

    /// <summary>The longest transcript of a voice note.</summary>
    public const int TranscriptMaxLength = 8000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the invitation.</summary>
    public Guid SurveyDispatchId { get; set; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid SurveyTemplateId { get; set; }

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the instrument.</summary>
    public string SurveyType { get; set; } = SurveyVocabulary.Nps;

    /// <summary>Gets or sets the score.</summary>
    public int Score { get; set; }

    /// <summary>Gets or sets the band.</summary>
    public string NormalizedBand { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the score opened a recovery case.</summary>
    public bool IsDetractor { get; set; }

    /// <summary>Gets or sets the comment.</summary>
    public string? CommentText { get; set; }

    /// <summary>Gets or sets the stored voice note.</summary>
    public string? VoicePath { get; set; }

    /// <summary>Gets or sets the length of the voice note.</summary>
    public int? VoiceDurationSeconds { get; set; }

    /// <summary>Gets or sets the transcript produced by the browser.</summary>
    public string? VoiceTranscript { get; set; }

    /// <summary>Gets or sets the sentiment, from -1 to 1.</summary>
    public decimal? SentimentScore { get; set; }

    /// <summary>Gets or sets the sentiment label.</summary>
    public string? SentimentLabel { get; set; }

    /// <summary>Gets or sets the themes found.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by a JSON converter.")]
    public List<string> SentimentTopics { get; set; } = [];

    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the technician.</summary>
    public Guid? TechnicianId { get; set; }

    /// <summary>Gets or sets the product line.</summary>
    public string? ProductLineCode { get; set; }

    /// <summary>Gets or sets the branch.</summary>
    public string? BranchCode { get; set; }

    /// <summary>Gets or sets how the score arrived.</summary>
    public string SubmittedVia { get; set; } = "landing_page";

    /// <summary>Gets or sets the locale of the survey.</summary>
    public string? Locale { get; set; }

    /// <summary>Gets or sets the address the score came from.</summary>
    public string? ClientIp { get; set; }

    /// <summary>Gets or sets the browser the score came from.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets when the score was recorded.</summary>
    public DateTime InitialClickedAt { get; set; }

    /// <summary>Gets or sets when the comment was last changed.</summary>
    public DateTime? CommentUpdatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
