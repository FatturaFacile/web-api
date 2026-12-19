// <copyright file="SubmitInterviewScorecardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Submits the scorecard of the signed in interviewer for an interview stage; a second submission for the same stage replaces the first.</summary>
public sealed record SubmitInterviewScorecardCommand : ICommand<ScorecardSubmissionDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid ApplicationId { get; init; }

    /// <summary>Gets the interview stage.</summary>
    public Optional<string?> Stage { get; init; }

    /// <summary>Gets the scores by criterion.</summary>
    public Optional<IReadOnlyList<ScorecardCriterionInput>?> CriteriaScores { get; init; }

    /// <summary>Gets the recommendation.</summary>
    public Optional<string?> Recommendation { get; init; }

    /// <summary>Gets the free notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets when the interview took place.</summary>
    public Optional<DateTime?> InterviewedAt { get; init; }
}
