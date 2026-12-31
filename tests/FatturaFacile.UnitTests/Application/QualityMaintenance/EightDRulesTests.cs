// <copyright file="EightDRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.UnitTests.Application.QualityMaintenance;

/// <summary>The completeness of the 8D disciplines and the stored data.</summary>
public sealed class EightDRulesTests
{
    /// <summary>An empty report only allows the disciplines without required data.</summary>
    [Fact]
    public void IsComplete_EmptyReport_IsFalseUpToSeven()
    {
        var report = new QmcEightDReport();

        for (var discipline = 1; discipline <= 7; discipline++)
        {
            Assert.False(EightDRules.IsComplete(report, [], discipline), string.Create(CultureInfo.InvariantCulture, $"D{discipline}"));
        }

        Assert.True(EightDRules.IsComplete(report, [], 8));
    }

    /// <summary>Filled data completes each discipline.</summary>
    [Fact]
    public void IsComplete_FilledReport_IsTrue()
    {
        var leader = Guid.NewGuid();
        var report = new QmcEightDReport
        {
            LeaderId = leader,
            Team = EightDJson.Team(leader, [new EightDTeamMember(leader, "lead")]),
            Problem = EightDJson.Problem(new Dictionary<string, string?>(StringComparer.Ordinal) { ["what"] = "Scratch", ["how_many"] = "3" }),
            Containment = EightDJson.Containment([new EightDContainmentStep("Sort", null, null, Done: true)], verified: true, verifiedAt: null),
            RootCause = EightDJson.RootCause(["Worn tool", " "], new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal), "Final check"),
            Prevention = EightDJson.Prevention([new EightDPreventionItem("sop", "Update the sheet", Done: false)]),
        };
        var action = new QmcEightDAction { Discipline = 5, Type = "corrective", Status = "done", EvidenceNotes = "Photo" };

        for (var discipline = 1; discipline <= 7; discipline++)
        {
            Assert.True(EightDRules.IsComplete(report, [action], discipline), string.Create(CultureInfo.InvariantCulture, $"D{discipline}"));
        }
    }

    /// <summary>Corrective actions need evidence to leave D6, and cancelled ones do not count.</summary>
    [Fact]
    public void IsComplete_CorrectiveActions_NeedEvidence()
    {
        var report = new QmcEightDReport();
        var bare = new QmcEightDAction { Discipline = 5, Type = "corrective", Status = "done" };
        var cancelled = new QmcEightDAction { Discipline = 5, Type = "corrective", Status = "cancelled" };
        var containment = new QmcEightDAction { Discipline = 3, Type = "containment" };

        Assert.False(EightDRules.IsComplete(report, [bare], 6));
        Assert.False(EightDRules.IsComplete(report, [cancelled], 5));
        Assert.True(EightDRules.IsComplete(report, [containment], 3));
    }

    /// <summary>Changing the leader or the recognition notes keeps the rest.</summary>
    [Fact]
    public void Json_Updates_KeepTheOtherData()
    {
        var leader = Guid.NewGuid();
        var team = EightDJson.WithLeader(EightDJson.Team(leaderId: null, [new EightDTeamMember(leader, "a")]), leader);
        var closure = EightDJson.Closure(EightDJson.Closure(current: null, "one"), "two");

        Assert.Contains("\"members\":[{", team, StringComparison.Ordinal);
        Assert.Contains(leader.ToString(), team, StringComparison.Ordinal);
        Assert.Contains("\"members\":[]", EightDJson.WithLeader(current: null, leader), StringComparison.Ordinal);
        Assert.Equal(/*lang=json,strict*/ "{\"recognition_notes\":\"two\"}", closure);
    }
}
