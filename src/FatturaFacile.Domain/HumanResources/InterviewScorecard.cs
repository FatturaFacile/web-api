// <copyright file="InterviewScorecard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The scorecard of one interviewer for one interview stage of a candidate application.</summary>
public sealed class InterviewScorecard : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the candidate application.</summary>
    public Guid CandidateApplicationId { get; set; }

    /// <summary>Gets or sets the interviewer.</summary>
    public Guid InterviewerUserId { get; set; }

    /// <summary>Gets or sets the name of the interviewer when it was submitted.</summary>
    public string? InterviewerName { get; set; }

    /// <summary>Gets or sets the interview stage.</summary>
    public string Stage { get; set; } = ApplicationStages.HrScreening;

    /// <summary>Gets or sets the scores by criterion as a JSON array of criterion, score and comment.</summary>
    public string CriteriaScores { get; set; } = "[]";

    /// <summary>Gets or sets the mean of the scores.</summary>
    public decimal OverallScore { get; set; }

    /// <summary>Gets or sets the recommendation.</summary>
    public string Recommendation { get; set; } = ScorecardRecommendations.Hire;

    /// <summary>Gets or sets the free notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets when the interview took place.</summary>
    public DateTime? InterviewedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
