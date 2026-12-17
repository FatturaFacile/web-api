// <copyright file="QualityEightDBookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The writing of the quality content into the 8D reports of quality maintenance.</summary>
public sealed class QualityEightDBookTests
{
    /// <summary>The kinds of tasks belong to D3, D5 and D7, and completed or verified reports are closed.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="discipline">The discipline.</param>
    [Theory]
    [InlineData("containment", 3)]
    [InlineData("corrective", 5)]
    [InlineData("preventive", 7)]
    public void Vocabulary_MapsKindsAndStatuses(string kind, int discipline)
    {
        Assert.Equal(discipline, QualityEightDVocabulary.DisciplineOf(kind));
        Assert.Equal("closed", QualityEightDVocabulary.StatusOf("completed"));
        Assert.Equal("closed", QualityEightDVocabulary.StatusOf("verified"));
        Assert.Equal("open", QualityEightDVocabulary.StatusOf("open"));
    }

    /// <summary>The root cause falls back to the why chain, and the escape point to the summary.</summary>
    [Fact]
    public void Apply_RecordsTheRootCause()
    {
        var report = new QmcEightDReport { Title = "Kept" };
        QualityEightDBook.Apply(report, new UpdateQualityEightDCommand
        {
            FiveWhys = new Optional<IReadOnlyList<QualityEightDFiveWhy>?>([new("Why?", "Too hot"), new(" ", " ")]),
        });
        Assert.Equal("Kept", report.Title);
        Assert.Equal("Too hot", QualityEightDBook.RootCauseOf(report));

        QualityEightDBook.DefaultEscapePoint(report);
        Assert.DoesNotContain("escape_point", report.RootCause, StringComparison.Ordinal);

        QualityEightDBook.Apply(report, new UpdateQualityEightDCommand
        {
            RootCauseSummary = new Optional<string?>("Oven drift"),
            EffectivenessCheckDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 31)),
        });
        QualityEightDBook.DefaultEscapePoint(report);

        Assert.Equal("Oven drift", QualityEightDBook.RootCauseOf(report));
        Assert.Contains("\"escape_point\":\"Oven drift\"", report.RootCause, StringComparison.Ordinal);
        Assert.Equal(new DateOnly(2030, 1, 31), QualityEightDBook.CheckDateOf(report));
    }

    /// <summary>The team keeps the lead owner and lists each member once.</summary>
    [Fact]
    public void Apply_RecordsTheTeam()
    {
        var (leader, member) = (Guid.NewGuid(), Guid.NewGuid());
        var report = new QmcEightDReport();

        QualityEightDBook.Apply(report, new UpdateQualityEightDCommand
        {
            LeadOwnerId = new Optional<Guid?>(leader),
            TeamMemberIds = new Optional<IReadOnlyList<Guid>?>([member, member]),
            ProblemDescription = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["what"] = "Cracks" }),
        });

        Assert.Equal(leader, report.LeaderId);
        Assert.Equal(report.Team!.IndexOf(member.ToString(), StringComparison.Ordinal), report.Team.LastIndexOf(member.ToString(), StringComparison.Ordinal));
        Assert.Contains("Cracks", report.Problem, StringComparison.Ordinal);
    }
}
