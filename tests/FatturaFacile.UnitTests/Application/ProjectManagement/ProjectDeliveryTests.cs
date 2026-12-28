// <copyright file="ProjectDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Baselines;
using FatturaFacile.Application.ProjectManagement.Templates;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.Application.ProjectManagement;

/// <summary>Baseline variance and template structures.</summary>
public sealed class ProjectDeliveryTests
{
    private static readonly DateOnly Monday = new(2026, 1, 5);

    /// <summary>Added, removed, changed and unchanged nodes are told apart.</summary>
    [Fact]
    public void Variance_ClassifiesNodes()
    {
        var kept = Node("Kept", 1);
        var moved = Node("Moved", 2);
        var dropped = Node("Dropped", 3);
        var frozen = BaselineSnapshots.TakeNodes([kept, moved, dropped]);
        var project = new PrjProject { PlannedStartDate = Monday, PlannedEndDate = Monday };
        var snapshot = new BaselineSnapshot(BaselineSnapshots.TakeProject(project, frozen), frozen, []);
        var baseline = new PrjWbsBaseline { BaselineNumber = 1, Snapshot = BaselineSnapshots.Write(snapshot) };
        moved.EndDate = Monday.AddDays(3);

        var variance = BaselineVariance.Compare(baseline, [kept, moved, Node("Added", 4)]);

        Assert.Equal(["unchanged", "changed", "added", "removed"], variance.Nodes.Select(n => n.Change));
        Assert.Equal(3, variance.Summary.FinishVarianceDays);
        Assert.Equal(0m, variance.Summary.PlannedHoursVariance);
        Assert.Equal(3, BaselineSnapshots.Describe(baseline).NodeCount);
    }

    /// <summary>Malformed structures and links to summary nodes are refused.</summary>
    /// <param name="json">The structure.</param>
    /// <param name="valid">Whether it can be instantiated.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":"A","ref":"a"},{"title":"B","ref":"b"}],"dependencies":[{"predecessor":"a","successor":"b","type":"SS"}]}""", true)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[null]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":" "}]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":"A","node_type":"x"}]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":"A","duration_days":-1}]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":"A","node_type":"milestone","children":[{"title":"B"}]}]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":"A","ref":"a","children":[{"title":"B","ref":"b"}]}],"dependencies":[{"predecessor":"a","successor":"b"}]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"nodes":[{"title":"A","ref":"a"}],"dependencies":[{"predecessor":"a","successor":"a"}]}""", false)]
    [InlineData("""{"nodes":""", false)]
    public void Structure_IsChecked(string json, bool valid) => Assert.Equal(valid, TemplateStructures.IsValid(TemplateStructures.Parse(json)));

    /// <summary>A captured WBS keeps offsets, durations and links.</summary>
    [Fact]
    public void Capture_KeepsOffsets_AndEnd()
    {
        var node = Node("A", 1);
        node.StartDate = Monday.AddDays(2);
        node.EndDate = Monday.AddDays(4);

        var structure = TemplateStructures.Capture(new PrjProject { PlannedStartDate = Monday }, [node], []);

        Assert.Equal(2, structure.Nodes![0].StartOffsetDays);
        Assert.Equal(3, structure.Nodes[0].DurationDays);
        Assert.Equal(Monday.AddDays(4), TemplateStructures.End(structure.Nodes, Monday));
        Assert.Equal(1, TemplateStructures.Count(structure.Nodes));
    }

    private static PrjWbsNode Node(string title, int order) => new()
    {
        Title = title,
        WbsCode = order.ToString(CultureInfo.InvariantCulture),
        SortOrder = order,
        StartDate = Monday,
        EndDate = Monday,
    };
}
