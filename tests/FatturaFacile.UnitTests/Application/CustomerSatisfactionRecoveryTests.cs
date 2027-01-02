// <copyright file="CustomerSatisfactionRecoveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.UnitTests.TestDoubles;
using Moq;

namespace FatturaFacile.UnitTests.Application;

/// <summary>
/// Unit tests of the bands, the recovery workflow, the SLA, the sentiment and the voice formats.
/// </summary>
public sealed class CustomerSatisfactionRecoveryTests
{
    private static readonly DateTime Due = new(2030, 3, 10, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>Scores fall in the band of their instrument.</summary>
    /// <param name="type">The instrument.</param>
    /// <param name="score">The score.</param>
    /// <param name="band">The expected band.</param>
    /// <param name="prompt">The expected question.</param>
    /// <param name="urgent">Whether it is urgent.</param>
    [Theory]
    [InlineData("nps", 9, "promoter", "high", false)]
    [InlineData("nps", 7, "passive", "mid", false)]
    [InlineData("nps", 3, "detractor", "low", true)]
    [InlineData("csat", 4, "satisfied", "high", false)]
    [InlineData("csat", 3, "neutral", "mid", false)]
    [InlineData("csat", 1, "dissatisfied", "low", true)]
    [InlineData("ces", 2, "satisfied", "high", false)]
    [InlineData("ces", 4, "neutral", "mid", false)]
    [InlineData("ces", 7, "dissatisfied", "low", true)]
    public void Scores_AreBanded(string type, int score, string band, string prompt, bool urgent)
    {
        Assert.Equal(band, SurveyScoring.Band(type, score));
        Assert.Equal(prompt, SurveyScoring.PromptKey(band));
        Assert.Equal(urgent, SurveyScoring.IsUrgent(type, score));
    }

    /// <summary>A high effort is the bad answer of CES; a low score is the bad answer of the others.</summary>
    [Fact]
    public void Detractors_DependOnTheInstrument()
    {
        Assert.True(SurveyScoring.IsDetractor("ces", 6, 5));
        Assert.False(SurveyScoring.IsDetractor("ces", 2, 5));
        Assert.True(SurveyScoring.IsDetractor("nps", 6, 6));
        Assert.False(SurveyScoring.IsDetractor("nps", 7, 6));
    }

    /// <summary>A case only moves forward, except for reopening a resolved one.</summary>
    [Fact]
    public void Workflow_LimitsTheMoves()
    {
        Assert.Contains(RecoveryWorkflow.Resolved, RecoveryWorkflow.Next(RecoveryWorkflow.Open));
        Assert.Contains(RecoveryWorkflow.InProgress, RecoveryWorkflow.Next(RecoveryWorkflow.Resolved));
        Assert.DoesNotContain(RecoveryWorkflow.Open, RecoveryWorkflow.Next(RecoveryWorkflow.InProgress));
        Assert.Empty(RecoveryWorkflow.Next(RecoveryWorkflow.Closed));
        Assert.True(RecoveryWorkflow.IsFinal(RecoveryWorkflow.Closed));
        Assert.False(RecoveryWorkflow.IsFinal(RecoveryWorkflow.PendingCustomer));
    }

    /// <summary>The SLA is missed by a late first contact, or by an open case past its due time.</summary>
    [Fact]
    public void Sla_IsBreachedByLateOrMissingContact()
    {
        var recovery = new DetractorRecoveryCase { SlaDueAt = Due };

        Assert.False(recovery.IsSlaBreached(Due.AddHours(-1)));
        Assert.True(recovery.IsSlaBreached(Due.AddHours(1)));
        recovery.FirstContactedAt = Due.AddHours(-2);
        Assert.False(recovery.IsSlaBreached(Due.AddDays(9)));
        recovery.FirstContactedAt = Due.AddHours(2);
        Assert.True(recovery.IsSlaBreached(Due));
    }

    /// <summary>The words of a comment give its score, label and themes.</summary>
    [Fact]
    public void Sentiment_ReadsWordsAndThemes()
    {
        var good = LexiconSentimentAnalyzer.Analyze("Sehr gut, schnell und freundlich!");
        var bad = LexiconSentimentAnalyzer.Analyze("Consegna in ritardo, prezzo caro.");
        var none = LexiconSentimentAnalyzer.Analyze("Nothing to add");

        Assert.Equal("positive", good.Label);
        Assert.Equal(1m, good.Score);
        Assert.Equal("negative", bad.Label);
        Assert.Contains("delivery", bad.Topics);
        Assert.Contains("price", bad.Topics);
        Assert.Equal("neutral", none.Label);
        Assert.Equal(0m, none.Score);
    }

    /// <summary>Only audio types are accepted, whatever their parameters.</summary>
    [Fact]
    public void VoiceFormats_MapBothWays()
    {
        Assert.Equal("webm", SurveyVoiceFormats.ExtensionOf("audio/webm;codecs=opus"));
        Assert.Null(SurveyVoiceFormats.ExtensionOf("text/plain"));
        Assert.Null(SurveyVoiceFormats.ExtensionOf(null));
        Assert.Equal("audio/mpeg", SurveyVoiceFormats.ContentTypeOf("a/voice/b.mp3"));
        Assert.Equal("application/octet-stream", SurveyVoiceFormats.ContentTypeOf("a/voice/b.bin"));
    }

    /// <summary>Erasing a customer removes the words, the audio and the address of the answers and keeps the score.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Erasure_WipesTheAnswers()
    {
        var customer = Guid.NewGuid();
        var responses = new InMemoryRepository<SurveyResponse>();
        var voices = new Mock<ISurveyVoiceStore>();
        await responses.AddAsync(
            new SurveyResponse { CustomerId = customer, Score = 3, CommentText = "Bad", VoicePath = "a/voice/b.webm", ClientIp = "203.0.113.7" },
            CancellationToken.None);
        var eraser = new SurveyPrivacyEraser(responses, voices.Object);

        Assert.Equal(1, await eraser.AnonymiseAsync(customer, CancellationToken.None));
        Assert.Equal(0, await eraser.AnonymiseAsync(customer, CancellationToken.None));
        var row = Assert.Single(await responses.ListAsync(cancellationToken: CancellationToken.None));
        Assert.Null(row.CommentText);
        Assert.Null(row.VoicePath);
        Assert.Null(row.ClientIp);
        Assert.Equal(3, row.Score);
        voices.Verify(v => v.Delete("a/voice/b.webm"), Times.Once);
    }
}
