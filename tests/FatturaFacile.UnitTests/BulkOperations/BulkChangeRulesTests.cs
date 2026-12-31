// <copyright file="BulkChangeRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.BulkOperations;

/// <summary>Quality rule sets, duplicate groups, update arithmetic, selection and scope.</summary>
public sealed class BulkChangeRulesTests
{
    private static readonly BulkEntityDefinition Products = BulkEntityRegistry.Find("products")!;

    /// <summary>Saved settings replace the defaults; unknown rules are ignored.</summary>
    [Fact]
    public void RuleSet_OverlaysSavedSettings()
    {
        var saved = new Dictionary<(string Type, string Code), BulkRuleSetting>
        {
            [("integrity", "price_outlier")] = new(Enabled: false, "info"),
            [("integrity", "unknown")] = new(Enabled: false, "error"),
        };

        var set = BulkQualityRuleSet.For(Products, saved);

        Assert.False(set.IsEnabled("integrity", "price_outlier"));
        Assert.Equal("info", set.Severity("price_outlier"));
        Assert.False(set.Knows("integrity", "unknown"));
        Assert.True(set.Knows("deduplication", "dedupe_sku"));
        Assert.Contains("trim", set.Normalizers());
        Assert.Equal("error", BulkQualityRuleSet.For(BulkEntityRegistry.Find("customers")!).Severity("invalid_iban"));
    }

    /// <summary>Only records with a complete, shared key form a group.</summary>
    [Fact]
    public void DuplicateGroups_IgnoreCaseAndBlanks()
    {
        var records = new[] { Record("a"), Record("A "), Record(sku: null), Record("b") };

        var groups = BulkDuplicateGroups.Find(Products, "sku", records);

        Assert.Equal("A", Assert.Single(groups).Value);
        Assert.Equal(2, groups[0].Records.Count);
    }

    /// <summary>Arithmetic rounds and stays inside the range of the field.</summary>
    /// <param name="mode">The mode.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="expected">The new value, or null when rejected.</param>
    [Theory]
    [InlineData("increase_percent", 10, "11")]
    [InlineData("decrease_percent", 50, "5")]
    [InlineData("increase_amount", 2.345, "12.35")]
    [InlineData("decrease_amount", 11, null)]
    public void Compute_AppliesArithmetic(string mode, double amount, string? expected)
    {
        var change = new BulkPlannedChange(Products.Field("sale_price")!, mode, Value: null, Math.Round((decimal)amount, 8, MidpointRounding.ToEven), Raw: null);
        var record = new BulkRecord(Guid.NewGuid(), new Dictionary<string, string?>(StringComparer.Ordinal) { ["sale_price"] = "10" });

        var (values, issues) = BulkUpdatePlanner.Compute([change], record);

        Assert.Equal(expected, values.GetValueOrDefault("sale_price"));
        Assert.Equal(expected is null ? 1 : 0, issues.Count);
    }

    /// <summary>Empty filters and searches do not narrow a selection.</summary>
    [Fact]
    public void Narrows_NeedsAnEffectiveCriterion()
    {
        var empty = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["sku"] = JsonSerializer.SerializeToElement(string.Empty) };

        Assert.False(BulkRecordSelector.Narrows(new BulkSelectionInput { Ids = [], Filters = empty, Search = " " }));
        Assert.True(BulkRecordSelector.Narrows(new BulkSelectionInput { Ids = ["x"] }));
    }

    /// <summary>A caller limited to some companies does not see operations run over more.</summary>
    [Fact]
    public void Scope_HidesWiderOperations()
    {
        var mine = Guid.NewGuid();
        var provider = new Mock<ICompanyBranchProvider>();
        _ = provider.SetupGet(p => p.ActiveCompanyId).Returns(mine);
        _ = provider.SetupGet(p => p.Branches).Returns(BranchScope.Unrestricted);
        var guard = new BulkScopeGuard(provider.Object);

        Assert.True(guard.Covers("chart_of_accounts", guard.Capture("chart_of_accounts")));
        Assert.False(guard.Covers("chart_of_accounts", new BulkScope()));
        Assert.False(guard.Covers("chart_of_accounts", new BulkScope([Guid.NewGuid()])));
        Assert.True(guard.Covers("customers", new BulkScope()));
    }

    private static BulkRecord Record(string? sku) => new(Guid.NewGuid(), new Dictionary<string, string?>(StringComparer.Ordinal) { ["sku"] = sku });
}
