// <copyright file="QuoteRevisionDifferTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Compare;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class QuoteRevisionDifferTests
{
    [Fact]
    public void Diff_MatchesRowsByOrigin_AndReportsAddedRemovedAndModified()
    {
        var first = QuotingTestData.Quote();
        var firstSection = QuotingTestData.Section(first, "Hardware");
        var kept = QuotingTestData.Line(first, "Server", price: 10m, sectionId: firstSection.Id);
        var dropped = QuotingTestData.Line(first, "Cable", price: 5m, sectionId: firstSection.Id, order: 1);
        var before = QuoteSnapshotBuilder.Build(first, [firstSection], [kept, dropped]);

        var second = QuotingTestData.Quote(sequence: 2);
        var secondSection = QuotingTestData.Section(second, "Hardware");
        secondSection.SetOrigin(firstSection.Id);
        var changed = QuotingTestData.Line(second, "Server", price: 12m, sectionId: secondSection.Id);
        changed.SetOrigin(kept.Id);
        var added = QuotingTestData.Line(second, "Rack", price: 8m, sectionId: secondSection.Id, order: 1);
        var after = QuoteSnapshotBuilder.Build(second, [secondSection], [changed, added]);

        var diff = QuoteRevisionDiffer.Diff("OFF-1", before, "OFF-2", after);

        Assert.Equal(("OFF-1", "OFF-2"), (diff.From, diff.To));
        Assert.Empty(diff.Sections.Added);
        Assert.Empty(diff.Sections.Removed);
        Assert.Empty(diff.Sections.Modified);
        Assert.Equal(["Rack"], diff.Lines.Added.Select(l => l.GetProperty("description").GetString()));
        Assert.Equal(["Cable"], diff.Lines.Removed.Select(l => l.GetProperty("description").GetString()));
        var modified = Assert.Single(diff.Lines.Modified);
        Assert.Equal((kept.Id.ToString(), "Server"), (modified.Key, modified.Label));
        var change = Assert.Single(modified.Changes);
        Assert.Equal("unit_price", change.Key);
        Assert.Equal((10m, 12m), (change.Value.From!.Value.GetDecimal(), change.Value.To!.Value.GetDecimal()));
        Assert.Equal(("15.00", "20.00", "5.00"), (diff.Totals["net"].From, diff.Totals["net"].To, diff.Totals["net"].Delta));
        Assert.Equal(("0.00", "0.00", "0.00"), (diff.Totals["tax"].From, diff.Totals["tax"].To, diff.Totals["tax"].Delta));
        Assert.Equal("5.00", diff.Totals["margin"].Delta);
        Assert.Equal("20.00", diff.Totals["gross"].To);
    }

    [Fact]
    public void Diff_ReportsAChangedSectionTitleAndNumbersThatDifferOnlyInScale()
    {
        var first = QuotingTestData.Quote();
        var section = QuotingTestData.Section(first, "Old");
        var line = QuotingTestData.Line(first, "Item", quantity: 2m, price: 1.5m, sectionId: section.Id);
        var before = QuoteSnapshotBuilder.Build(first, [section], [line]);

        var second = QuotingTestData.Quote(sequence: 2);
        var renamed = QuotingTestData.Section(second, "New");
        renamed.SetOrigin(section.Id);
        var same = QuotingTestData.Line(second, "Item", quantity: 2.0000m, price: 1.50m, sectionId: renamed.Id);
        same.SetOrigin(line.Id);
        var after = QuoteSnapshotBuilder.Build(second, [renamed], [same]);

        var diff = QuoteRevisionDiffer.Diff("A", before, "B", after);

        var title = Assert.Single(diff.Sections.Modified);
        Assert.Equal(("New", "title"), (title.Label, Assert.Single(title.Changes).Key));
        Assert.Empty(diff.Lines.Modified);
        Assert.Equal("0.00", diff.Totals["net"].Delta);
    }

    [Fact]
    public void Diff_ShowsAMissingValueAsNull()
    {
        var first = QuotingTestData.Quote();
        var line = QuotingTestData.Line(first, "Alt", mode: CpqSelectionModes.AlternativeGroup, group: "g");
        var before = QuoteSnapshotBuilder.Build(first, [], [line]);
        var second = QuotingTestData.Quote(sequence: 2);
        var next = QuotingTestData.Line(second, "Alt", mode: CpqSelectionModes.AlternativeGroup, group: null);
        next.SetOrigin(line.Id);
        var after = QuoteSnapshotBuilder.Build(second, [], [next]);

        var diff = QuoteRevisionDiffer.Diff("A", before, "B", after);

        var group = Assert.Single(Assert.Single(diff.Lines.Modified).Changes);
        Assert.Equal(("alternative_group", "g", null), (group.Key, group.Value.From!.Value.GetString(), group.Value.To));
    }

    [Fact]
    public void Diff_RefusesMissingSnapshots()
    {
        var snapshot = QuoteSnapshotBuilder.Build(QuotingTestData.Quote(), [], []);
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDiffer.Diff("A", null!, "B", snapshot));
        Assert.Throws<ArgumentNullException>(() => QuoteRevisionDiffer.Diff("A", snapshot, "B", null!));
    }
}
