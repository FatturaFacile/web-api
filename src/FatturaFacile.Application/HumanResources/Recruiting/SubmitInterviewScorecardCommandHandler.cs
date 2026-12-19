// <copyright file="SubmitInterviewScorecardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="SubmitInterviewScorecardCommand"/>: the overall score is the mean of the criteria and one interviewer has one scorecard per stage.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="scorecards">The interview scorecards.</param>
/// <param name="currentUser">The signed in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitInterviewScorecardCommandHandler(CandidateFinder finder, IRepository<InterviewScorecard> scorecards, ICurrentUserService currentUser, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitInterviewScorecardCommand, ScorecardSubmissionDto>
{
    /// <inheritdoc/>
    public Task<ScorecardSubmissionDto> Handle(SubmitInterviewScorecardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScorecardSubmissionDto> HandleCoreAsync(SubmitInterviewScorecardCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.ApplicationId, cancellationToken).ConfigureAwait(false);
        var criteria = request.CriteriaScores.Value!
            .Select(x => new ScorecardCriterionDto
            {
                Criterion = x.Criterion.Value!.Trim(),
                Score = x.Score.Value!.Value,
                Comment = x.Comment.Or(fallback: null) is { Length: > 0 } comment ? comment : null,
            })
            .ToList();
        var interviewer = currentUser.UserId.GetValueOrDefault();
        var stage = request.Stage.Value!;
        var scorecard = (await scorecards.ListAsync(x => x.CandidateApplicationId == application.Id && x.InterviewerUserId == interviewer && x.Stage == stage, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = scorecard is null;
        scorecard ??= new InterviewScorecard { CandidateApplicationId = application.Id, InterviewerUserId = interviewer, Stage = stage };
        scorecard.InterviewerName = currentUser.Email;
        scorecard.CriteriaScores = ScorecardViews.Serialize(criteria);
        scorecard.OverallScore = Math.Round((decimal)criteria.Average(x => x.Score), 2, MidpointRounding.AwayFromZero);
        scorecard.Recommendation = request.Recommendation.Value!;
        scorecard.Notes = request.Notes.Or(fallback: null) is { Length: > 0 } notes ? notes : null;
        scorecard.InterviewedAt = request.InterviewedAt.Or(fallback: null) ?? scorecard.InterviewedAt ?? clock.GetUtcNow().UtcDateTime;
        if (created)
        {
            await scorecards.AddAsync(scorecard, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            scorecards.Update(scorecard);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScorecardSubmissionDto(ScorecardViews.ScorecardOf(scorecard), created);
    }
}
