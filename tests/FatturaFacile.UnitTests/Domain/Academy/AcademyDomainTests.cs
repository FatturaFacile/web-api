// <copyright file="AcademyDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;

namespace FatturaFacile.UnitTests.Domain.Academy;

public sealed class AcademyDomainTests
{
    [Theory]
    [InlineData("it-IT", "it-IT")]
    [InlineData(" de-CH ", "de-CH")]
    [InlineData("it", "it-CH")]
    [InlineData("DE", "de-CH")]
    [InlineData("fr-FR", "fr-CH")]
    [InlineData("es", "en")]
    [InlineData("x", "en")]
    [InlineData(null, "en")]
    public void FromInput_ResolvesTheContentLocale(string? input, string expected) => Assert.Equal(expected, AcademyLocales.FromInput(input));

    [Theory]
    [InlineData("it-CH", "it-CH,it-IT,en")]
    [InlineData("it-IT", "it-IT,it-CH,en")]
    [InlineData("de-CH", "de-CH,en")]
    [InlineData("fr-CH", "fr-CH,en")]
    [InlineData("en", "en")]
    public void FallbackChain_EndsInEnglish(string locale, string expected) => Assert.Equal(expected, string.Join(',', AcademyLocales.FallbackChain(locale)));

    [Fact]
    public void Texts_FallBackAndMayBeMissing()
    {
        var track = new AcademyLearningTrack("code");
        track.Describe(AcademyDifficulties.Advanced, 2, new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal)
        {
            ["de-CH"] = new Dictionary<string, string>(StringComparer.Ordinal) { ["title"] = string.Empty },
            ["en"] = new Dictionary<string, string>(StringComparer.Ordinal) { ["title"] = "Title" },
        });

        Assert.Equal("Title", track.Text("title", "de-CH"));
        Assert.Equal(string.Empty, track.Text("description", "de-CH"));
        Assert.Equal(2, track.SortOrder);
    }

    [Fact]
    public void TourStep_UsesTheLocaleThenEnglishThenNothing()
    {
        var step = new GuidedTourStep("/r", "s", new Dictionary<string, string>(StringComparer.Ordinal) { ["en"] = "Press", ["fr-CH"] = "Cliquez" });

        Assert.Equal("Cliquez", step.TextFor("fr-CH"));
        Assert.Equal("Press", step.TextFor("it-CH"));
        Assert.Equal(string.Empty, new GuidedTourStep("/r", "s", new Dictionary<string, string>(StringComparer.Ordinal)).TextFor("en"));
        Assert.Equal("bottom", step.Placement);
    }

    [Fact]
    public void Mission_NeedsATargetEvent()
    {
        var mission = new InteractiveMission(Guid.NewGuid(), "m");

        _ = Assert.Throws<ArgumentException>(() => mission.Reward(1, null, new VerificationRule(" ")));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => mission.Place(Guid.NewGuid(), 0, AcademyDifficulties.Beginner));
        Assert.True(new VerificationRule("e").SandboxOnly);
    }

    [Fact]
    public void Certificate_TruncatesALongHolderName()
    {
        var certificate = new AcademyCertificate(Guid.NewGuid(), Guid.NewGuid(), "ACA-1", new string('a', 250), 1, DateTime.UtcNow);

        Assert.Equal(AcademyCertificate.HolderNameMaxLength, certificate.HolderName.Length);
    }

    [Fact]
    public void Progress_IsCompletedOnce()
    {
        var progress = new UserAcademyProgress(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null);
        Assert.Equal(AcademyProgressStatuses.Started, progress.Status);

        progress.Complete(10, "badge", DateTime.UtcNow);

        Assert.Equal(AcademyProgressStatuses.Completed, progress.Status);
        Assert.Equal(10, progress.XpAwarded);
        Assert.NotNull(progress.CompletedAt);
    }
}
