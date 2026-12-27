// <copyright file="GovernanceFindingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;

namespace FatturaFacile.UnitTests.Governance;

/// <summary>The state machines and terms of audits, findings and actions.</summary>
public sealed class GovernanceFindingTests
{
    /// <summary>Every transition target is itself a known status.</summary>
    [Fact]
    public void Transitions_OnlyReachKnownStatuses()
    {
        foreach (var map in new[] { GovAuditStatuses.Transitions, GovFindingStatuses.Transitions, GovActionStatuses.Transitions })
        {
            Assert.All(map.Values.SelectMany(v => v), target => Assert.True(map.ContainsKey(target)));
        }
    }

    /// <summary>The more serious a finding, the shorter the term of its actions.</summary>
    [Fact]
    public void MaxActionDays_ShrinkWithTheSeverity()
    {
        List<int> days = [.. GovSeverities.All.Select(s => GovSeverities.MaxActionDays[s])];

        Assert.Equal([365, 180, 90, 30], days);
    }

    /// <summary>A verified or cancelled action never changes again.</summary>
    [Fact]
    public void SettledActions_HaveNoWayOut()
    {
        Assert.Empty(GovActionStatuses.Transitions[GovActionStatuses.Verified]);
        Assert.Empty(GovActionStatuses.Transitions[GovActionStatuses.Cancelled]);
    }
}
