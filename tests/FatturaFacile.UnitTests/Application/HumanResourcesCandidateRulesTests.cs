// <copyright file="HumanResourcesCandidateRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the candidate applications: pipeline moves, scorecards, offer letters and the field rules of the commands.</summary>
public sealed class HumanResourcesCandidateRulesTests
{
    /// <summary>An application moves between any two open stages, reopens from rejected and never moves to or from hired.</summary>
    /// <param name="from">The stage left.</param>
    /// <param name="to">The stage asked for.</param>
    /// <param name="allowed">Whether the move is allowed.</param>
    [Theory]
    [InlineData("applied", "hr_screening", true)]
    [InlineData("offer_extended", "applied", true)]
    [InlineData("hr_screening", "rejected", true)]
    [InlineData("rejected", "applied", true)]
    [InlineData("rejected", "hr_screening", false)]
    [InlineData("applied", "applied", false)]
    [InlineData("applied", "hired", false)]
    [InlineData("hired", "applied", false)]
    [InlineData("hired", "hired", false)]
    public void Stages_FollowThePipelineRules(string from, string to, bool allowed) => Assert.Equal(allowed, CandidateStageRules.CanMove(from, to));

    /// <summary>The stage rules refuse missing stages.</summary>
    [Fact]
    public void Stages_RefuseMissingValues()
    {
        Assert.Throws<ArgumentNullException>(() => CandidateStageRules.CanMove(null!, "applied"));
        Assert.Throws<ArgumentNullException>(() => CandidateStageRules.CanMove("applied", null!));
    }

    /// <summary>The criteria of a scorecard are written and read back, and a broken text leaves none.</summary>
    [Fact]
    public void Scorecards_KeepTheirCriteria()
    {
        var written = ScorecardViews.Serialize([new ScorecardCriterionDto { Criterion = "Fit", Score = 4, Comment = "Good" }, new ScorecardCriterionDto { Criterion = "Skills", Score = 5 }]);
        Assert.Contains("\"criterion\":\"Fit\"", written, StringComparison.Ordinal);
        var read = ScorecardViews.Criteria(written);
        Assert.Equal(2, read.Count);
        Assert.Equal("Good", read[0].Comment);
        Assert.Null(read[1].Comment);
        Assert.Empty(ScorecardViews.Criteria(null));
        Assert.Empty(ScorecardViews.Criteria(" "));
        Assert.Empty(ScorecardViews.Criteria("null"));
        Assert.Empty(ScorecardViews.Criteria("broken"));
        var view = ScorecardViews.ScorecardOf(new InterviewScorecard { CandidateApplicationId = Guid.NewGuid(), CriteriaScores = written, OverallScore = 4.505m, Stage = ApplicationStages.HrScreening });
        Assert.Equal(4.51m, view.OverallScore);
        Assert.Equal(2, view.CriteriaScores.Count);
        Assert.Throws<ArgumentNullException>(() => ScorecardViews.ScorecardOf(null!));
    }

    /// <summary>A card shows the scorecard figures that were passed in.</summary>
    [Fact]
    public void Cards_ShowTheScorecardFigures()
    {
        var protector = new Mock<ISecretProtector>();
        protector.Setup(x => x.Unprotect(It.IsAny<string>())).Returns((string value) => value);
        var card = CandidateViews.CardOf(new CandidateApplication { FirstName = "a", LastName = "b" }, "Title", protector.Object, 2, 3.5m);
        Assert.Equal(2, card.ScorecardsCount);
        Assert.Equal(3.5m, card.AverageScore);
        var detail = new CandidateApplicationDto(card) { Notes = "n" };
        Assert.Equal("a b", detail.FullName);
        Assert.Equal("n", detail.Notes);
    }

    /// <summary>The offer letter is written in the language of the candidate and mentions the validity only when there is one.</summary>
    /// <param name="locale">The locale of the offer.</param>
    /// <param name="greeting">The greeting expected.</param>
    [Theory]
    [InlineData("it-CH", "Gentile Ada Lovelace,")]
    [InlineData("de-CH", "Guten Tag Ada Lovelace,")]
    [InlineData("fr-CH", "Bonjour Ada Lovelace,")]
    [InlineData("it-IT", "Gentile Ada Lovelace,")]
    [InlineData("en", "Dear Ada Lovelace,")]
    public void OfferLetters_AreWrittenInTheLanguageOfTheCandidate(string locale, string greeting)
    {
        var offer = new JobOffer { Locale = locale, ProposedSalary = 90000m, Currency = "CHF", StartDate = new DateOnly(2027, 3, 1), EmploymentType = "full_time", ContractType = "permanent", WeeklyHours = 40m, ProbationMonths = 3 };
        var without = JobOfferLetter.Render(offer, "Ada Lovelace", "Engineer");
        Assert.StartsWith(greeting, without, StringComparison.Ordinal);
        Assert.Contains("Engineer", without, StringComparison.Ordinal);
        Assert.Contains("90000.00 CHF", without, StringComparison.Ordinal);
        Assert.Contains("2027-03-01", without, StringComparison.Ordinal);
        Assert.DoesNotContain("2027-02-01", without, StringComparison.Ordinal);
        offer.ValidUntil = new DateOnly(2027, 2, 1);
        Assert.Contains("2027-02-01", JobOfferLetter.Render(offer, "Ada Lovelace", "Engineer"), StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => JobOfferLetter.Render(null!, "Ada", "Engineer"));
    }

    /// <summary>The errors carry stable codes.</summary>
    [Fact]
    public void Errors_CarryStableCodes()
    {
        Assert.Equal("hr_candidate_application_not_found", CandidateErrors.NotFound().Code);
        Assert.Equal("hr_candidate_cv_not_found", CandidateErrors.CvNotFound().Code);
        Assert.Equal("hr_candidate_already_hired", CandidateErrors.AlreadyHired().Code);
        Assert.Equal("hr_candidate_invalid_stage_transition", CandidateErrors.InvalidTransition("a", "b").Code);
        Assert.Equal("hr_candidate_stage_disabled", CandidateErrors.StageDisabled("x").Code);
        Assert.Equal("hr_candidate_consent_expired", CandidateErrors.ConsentExpired().Code);
        Assert.Equal("hr_candidate_offer_not_signed", CandidateErrors.OfferNotSigned().Code);
        Assert.Equal("hr_job_offer_already_exists", CandidateErrors.OfferAlreadyExists().Code);
        Assert.Equal("hr_job_offer_not_declinable", CandidateErrors.OfferNotDeclinable("signed").Code);
    }

    /// <summary>The move needs a stage, and rejecting needs a reason.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MoveCommands_AreValidated()
    {
        var validator = new MoveCandidateApplicationCommandValidator();
        var empty = await validator.ValidateAsync(new MoveCandidateApplicationCommand());
        Assert.Contains(empty.Errors, x => string.Equals(x.PropertyName, "stage", StringComparison.Ordinal));
        var rejecting = await validator.ValidateAsync(new MoveCandidateApplicationCommand { Stage = new Optional<string?>("rejected") });
        Assert.Contains(rejecting.Errors, x => string.Equals(x.PropertyName, "rejection_reason_code", StringComparison.Ordinal));
        var reasoned = await validator.ValidateAsync(new MoveCandidateApplicationCommand { Stage = new Optional<string?>("rejected"), RejectionReasonCode = new Optional<string?>("other") });
        Assert.True(reasoned.IsValid);
        var plain = await validator.ValidateAsync(new MoveCandidateApplicationCommand { Stage = new Optional<string?>("hr_screening"), BoardPosition = new Optional<int?>(0) });
        Assert.True(plain.IsValid);
    }

    /// <summary>The consent can only be extended by the months the settings allow.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ConsentCommands_AreValidated()
    {
        var validator = new ExtendCandidateConsentCommandValidator();
        Assert.False((await validator.ValidateAsync(new ExtendCandidateConsentCommand(Guid.NewGuid(), default))).IsValid);
        Assert.False((await validator.ValidateAsync(new ExtendCandidateConsentCommand(Guid.NewGuid(), new Optional<int?>(9)))).IsValid);
        Assert.True((await validator.ValidateAsync(new ExtendCandidateConsentCommand(Guid.NewGuid(), new Optional<int?>(6)))).IsValid);
        Assert.True((await validator.ValidateAsync(new ExtendCandidateConsentCommand(Guid.NewGuid(), new Optional<int?>(12)))).IsValid);
    }

    /// <summary>The scorecard needs between 1 and 30 criteria that are scored from 1 to 5.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ScorecardCommands_AreValidated()
    {
        var validator = new SubmitInterviewScorecardCommandValidator();
        var empty = await validator.ValidateAsync(new SubmitInterviewScorecardCommand());
        Assert.Contains(empty.Errors, x => string.Equals(x.PropertyName, "criteria_scores", StringComparison.Ordinal));
        var none = await validator.ValidateAsync(Scorecard([]));
        Assert.Contains(none.Errors, x => string.Equals(x.PropertyName, "criteria_scores", StringComparison.Ordinal));
        var many = await validator.ValidateAsync(Scorecard([.. Enumerable.Range(0, 31).Select(_ => Criterion("Fit", 3))]));
        Assert.Contains(many.Errors, x => string.Equals(x.PropertyName, "criteria_scores", StringComparison.Ordinal));
        var broken = await validator.ValidateAsync(Scorecard([Criterion("Fit", 6), Criterion(null, 3), new ScorecardCriterionInput()]));
        Assert.Contains(broken.Errors, x => string.Equals(x.PropertyName, "criteria_scores.0.score", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, x => string.Equals(x.PropertyName, "criteria_scores.1.criterion", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, x => string.Equals(x.PropertyName, "criteria_scores.2.score", StringComparison.Ordinal));
        Assert.True((await validator.ValidateAsync(Scorecard([Criterion("Fit", 1), Criterion("Skills", 5)]))).IsValid);
    }

    /// <summary>The offer needs a salary and a start date, and its terms stay inside their limits.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OfferCommands_AreValidated()
    {
        var validator = new CreateCandidateOfferCommandValidator();
        var empty = await validator.ValidateAsync(new CreateCandidateOfferCommand());
        Assert.Contains(empty.Errors, x => string.Equals(x.PropertyName, "proposed_salary", StringComparison.Ordinal));
        Assert.Contains(empty.Errors, x => string.Equals(x.PropertyName, "start_date", StringComparison.Ordinal));
        var broken = await validator.ValidateAsync(
            new CreateCandidateOfferCommand
            {
                ProposedSalary = new Optional<decimal?>(-1m),
                StartDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
                Currency = new Optional<string?>("USD"),
                WeeklyHours = new Optional<decimal?>(0.5m),
                ProbationMonths = new Optional<int?>(13),
                ContractType = new Optional<string?>("forever"),
                EmploymentType = new Optional<string?>("forever"),
            });
        foreach (var key in new[] { "proposed_salary", "currency", "weekly_hours", "probation_months", "contract_type", "employment_type" })
        {
            Assert.Contains(broken.Errors, x => string.Equals(x.PropertyName, key, StringComparison.Ordinal));
        }

        var valid = await validator.ValidateAsync(new CreateCandidateOfferCommand { ProposedSalary = new Optional<decimal?>(1000m), StartDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)), WeeklyHours = new Optional<decimal?>(60m), ProbationMonths = new Optional<int?>(12) });
        Assert.True(valid.IsValid);
    }

    /// <summary>The update and decline notes have a length limit.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task NoteCommands_AreValidated()
    {
        var update = new UpdateCandidateApplicationCommandValidator();
        Assert.True((await update.ValidateAsync(new UpdateCandidateApplicationCommand(Guid.NewGuid(), default, default))).IsValid);
        Assert.False((await update.ValidateAsync(new UpdateCandidateApplicationCommand(Guid.NewGuid(), new Optional<string?>(new string('n', 20_001)), default))).IsValid);
        Assert.False((await update.ValidateAsync(new UpdateCandidateApplicationCommand(Guid.NewGuid(), default, new Optional<string?>(new string('9', 51))))).IsValid);
        var decline = new DeclineJobOfferCommandValidator();
        Assert.True((await decline.ValidateAsync(new DeclineJobOfferCommand(Guid.NewGuid(), default))).IsValid);
        Assert.False((await decline.ValidateAsync(new DeclineJobOfferCommand(Guid.NewGuid(), new Optional<string?>(new string('n', 2001))))).IsValid);
    }

    private static SubmitInterviewScorecardCommand Scorecard(IReadOnlyList<ScorecardCriterionInput> criteria) =>
        new()
        {
            Stage = new Optional<string?>("hr_screening"),
            Recommendation = new Optional<string?>("hire"),
            CriteriaScores = new Optional<IReadOnlyList<ScorecardCriterionInput>?>(criteria),
        };

    private static ScorecardCriterionInput Criterion(string? name, int score) => new() { Criterion = new Optional<string?>(name), Score = new Optional<int?>(score) };
}
