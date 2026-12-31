// <copyright file="AnalyticalAccountingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application;
using FatturaFacile.Application.AnalyticalAccounting;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AnalyticalAccounting;

/// <summary>The hierarchy rules, the tree views, the JSON columns, the usage check and the maps of the analytical accounting module.</summary>
public sealed class AnalyticalAccountingTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AnalyticalAccountingMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<AnalyticalAccountingMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Registration_AddsTheServicesAndTheNamespace()
    {
        var services = new ServiceCollection().AddAnalyticalAccounting();

        Assert.Contains(services, d => d.ServiceType == typeof(CenterLookups));
        Assert.Contains(services, d => d.ServiceType == typeof(CenterUsage));
        Assert.Contains("FatturaFacile.Application.AnalyticalAccounting", ApplicationLayerRegistration.RegisteredNamespaces);
        Assert.Throws<ArgumentNullException>(() => AnalyticalAccountingRegistration.AddAnalyticalAccounting(services: null!));
    }

    [Fact]
    public void Hierarchy_AcceptsARootAndAValidChild()
    {
        var root = Center("A");
        var tree = CenterTree.Map([root]);

        CenterHierarchy.AssertValid(tree, Guid.CreateVersion7(), new HierarchyNode(ParentId: null, "COST_CENTER", ValidFrom: null, ValidTo: null));
        CenterHierarchy.AssertValid(tree, Guid.CreateVersion7(), new HierarchyNode(root.Id, "COST_CENTER", new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31)));
        Assert.Throws<ArgumentNullException>(() => CenterHierarchy.AssertValid(tree: null!, Guid.Empty, new HierarchyNode(null, "COST_CENTER", null, null)));
        Assert.Throws<ArgumentNullException>(() => CenterHierarchy.AssertValid(tree, Guid.Empty, candidate: null!));
    }

    [Fact]
    public void Hierarchy_RefusesABrokenTree()
    {
        var root = Center("A");
        var child = Center("B", root);
        var windowed = Center("W");
        windowed.ValidFrom = new DateOnly(2027, 3, 1);
        windowed.ValidTo = new DateOnly(2027, 6, 30);
        var tree = CenterTree.Map([root, child, windowed]);
        var fresh = Guid.CreateVersion7();

        Assert.Equal("analytical_center_own_parent", Code(() => CenterHierarchy.AssertValid(tree, root.Id, new HierarchyNode(root.Id, "COST_CENTER", null, null))));
        Assert.Equal("analytical_center_parent_missing", Code(() => CenterHierarchy.AssertValid(tree, fresh, new HierarchyNode(Guid.CreateVersion7(), "COST_CENTER", null, null))));
        Assert.Equal("analytical_center_cycle", Code(() => CenterHierarchy.AssertValid(tree, root.Id, new HierarchyNode(child.Id, "COST_CENTER", null, null))));
        Assert.Equal("analytical_center_profit_under_cost", Code(() => CenterHierarchy.AssertValid(tree, fresh, new HierarchyNode(root.Id, "PROFIT_CENTER", null, null))));
        Assert.Equal("analytical_center_valid_before_parent", Code(() => CenterHierarchy.AssertValid(tree, fresh, new HierarchyNode(windowed.Id, "COST_CENTER", new DateOnly(2027, 2, 1), new DateOnly(2027, 4, 1)))));
        Assert.Equal("analytical_center_valid_after_parent", Code(() => CenterHierarchy.AssertValid(tree, fresh, new HierarchyNode(windowed.Id, "COST_CENTER", new DateOnly(2027, 4, 1), new DateOnly(2027, 7, 1)))));
        Assert.Equal("analytical_center_valid_after_parent", Code(() => CenterHierarchy.AssertValid(tree, fresh, new HierarchyNode(windowed.Id, "COST_CENTER", ValidFrom: null, ValidTo: null))));
    }

    [Fact]
    public void Hierarchy_RefusesATreeDeeperThanTenLevelsBelowTheRoot()
    {
        var chain = new List<AnalyticalCenter> { Center("L0") };
        for (var level = 1; level <= CenterHierarchy.MaxDepth; level++)
        {
            chain.Add(Center("L" + level.ToString(System.Globalization.CultureInfo.InvariantCulture), chain[^1]));
        }

        var tree = CenterTree.Map(chain);

        Assert.Equal(CenterHierarchy.MaxDepth, CenterHierarchy.DepthOf(tree, chain[^1].Id));
        Assert.Equal("analytical_center_too_deep", Code(() => CenterHierarchy.AssertValid(tree, Guid.CreateVersion7(), new HierarchyNode(chain[^1].Id, "COST_CENTER", null, null))));
        CenterHierarchy.AssertValid(tree, Guid.CreateVersion7(), new HierarchyNode(chain[^2].Id, "COST_CENTER", null, null));
    }

    [Fact]
    public void Hierarchy_WalksUpAndDown_AndSurvivesALoop()
    {
        var root = Center("A");
        var mid = Center("B", root);
        var leaf = Center("C", mid);
        var other = Center("D", root);
        var tree = CenterTree.Map([root, mid, leaf, other]);

        Assert.Equal([leaf.Id, mid.Id, root.Id], CenterHierarchy.AncestorIds(tree, leaf.Id));
        Assert.Equal([mid.Id, other.Id, leaf.Id], CenterHierarchy.DescendantIds(tree, root.Id));
        Assert.Empty(CenterHierarchy.DescendantIds(tree, leaf.Id));
        Assert.Empty(CenterHierarchy.AncestorIds(tree, Guid.CreateVersion7()));
        Assert.Equal(2, CenterHierarchy.DepthOf(tree, leaf.Id));
        Assert.Equal(0, CenterHierarchy.DepthOf(tree, Guid.CreateVersion7()));
        Assert.Equal($"/{root.Id}/{mid.Id}/{leaf.Id}/", CenterHierarchy.PathOf(tree, leaf.Id));

        var a = Center("X");
        var b = Center("Y", a);
        a.ParentId = b.Id;
        var loop = CenterTree.Map([a, b]);
        Assert.Equal(2, CenterHierarchy.AncestorIds(loop, a.Id).Count);
        Assert.Equal([b.Id, a.Id], CenterHierarchy.DescendantIds(loop, a.Id));
        Assert.Throws<ArgumentNullException>(() => CenterHierarchy.AncestorIds(tree: null!, Guid.Empty));
        Assert.Throws<ArgumentNullException>(() => CenterHierarchy.DescendantIds(tree: null!, Guid.Empty));
    }

    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("analytical_center_not_found", AnalyticalErrors.CenterNotFound().Code);
        Assert.Equal("analytical_rule_not_found", AnalyticalErrors.RuleNotFound().Code);
        Assert.Equal("analytical_center_has_children", AnalyticalErrors.HasChildren().Code);
        Assert.Equal("analytical_center_in_use", AnalyticalErrors.InUse().Code);
        Assert.Contains("10", AnalyticalErrors.TooDeep(10).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Tree_RefreshesPathsAndDepths_AndReportsOnlyTheChangedCenters()
    {
        var root = Center("A");
        var child = Center("B", root);
        var all = new List<AnalyticalCenter> { root, child };

        var first = CenterTree.RefreshPaths(all);
        var nested = (child.Depth, child.Path);
        var again = CenterTree.RefreshPaths(all);
        child.ParentId = null;
        var moved = CenterTree.RefreshPaths(all);

        Assert.Equal(2, first.Count);
        Assert.Equal((1, $"/{root.Id}/{child.Id}/"), nested);
        Assert.Empty(again);
        Assert.Equal([child], moved);
        Assert.Equal((0, $"/{child.Id}/"), (child.Depth, child.Path));
        Assert.Throws<ArgumentNullException>(() => CenterTree.RefreshPaths(null!));
        Assert.Throws<ArgumentNullException>(() => CenterTree.Map(null!));
    }

    [Fact]
    public void Tree_OrdersByCode_AndKeepsTheActiveOnes()
    {
        var b = Center("b");
        var a = Center("a");
        var off = Center("c", active: false);

        Assert.Equal([a, b, off], CenterTree.Ordered([b, off, a], activeOnly: false));
        Assert.Equal([a, b], CenterTree.Ordered([b, off, a], activeOnly: true));
        Assert.Throws<ArgumentNullException>(() => CenterTree.Ordered(null!, activeOnly: false));
    }

    [Fact]
    public void Tree_IsNestedFlatAndLimitedToASubtree()
    {
        var root = Center("A");
        var second = Center("Z", root);
        var first = Center("B", root);
        var grandchild = Center("C", first);
        var other = Center("Q");
        var ordered = CenterTree.Ordered([root, second, first, grandchild, other], activeOnly: false);

        var nested = CenterTree.Nested(ordered, rootId: null, Mapper);
        var subtree = CenterTree.Nested(ordered, first.Id, Mapper);
        var missing = CenterTree.Nested(ordered, Guid.CreateVersion7(), Mapper);
        var flat = CenterTree.DepthFirst(ordered);

        Assert.Equal(["A", "Q"], nested.Select(n => n.Code));
        Assert.Equal(["B", "Z"], nested[0].Children.Select(n => n.Code));
        Assert.Equal("C", nested[0].Children[0].Children[0].Code);
        Assert.Equal(["B"], subtree.Select(n => n.Code));
        Assert.Single(subtree[0].Children);
        Assert.Empty(missing);
        Assert.Equal(["A", "B", "C", "Z", "Q"], flat.Select(c => c.Code));
        Assert.Throws<ArgumentNullException>(() => CenterTree.Nested(null!, null, Mapper));
        Assert.Throws<ArgumentNullException>(() => CenterTree.Nested(ordered, null, null!));
        Assert.Throws<ArgumentNullException>(() => CenterTree.DepthFirst(null!));
    }

    [Fact]
    public void Tree_HidesTheChildrenOfAFilteredParent()
    {
        var root = Center("A", active: false);
        var child = Center("B", root);
        var ordered = CenterTree.Ordered([root, child], activeOnly: true);

        Assert.Empty(CenterTree.Nested(ordered, rootId: null, Mapper));
        Assert.Empty(CenterTree.DepthFirst(ordered));
    }

    [Fact]
    public void Maps_ReadTheJsonColumns()
    {
        var center = Center("A");
        center.NameTranslationsJson = /*lang=json,strict*/ """{"it":"Uno","de":null}""";
        center.MetadataJson = /*lang=json,strict*/ """{"floor":3}""";
        var plain = Center("B");

        var dto = Mapper.Map<CenterDto>(center);
        var empty = Mapper.Map<CenterDto>(plain);

        Assert.Equal(("Uno", 1), (dto.NameTranslations!["it"], dto.NameTranslations.Count));
        Assert.Equal(3, dto.Metadata!.Value.GetProperty("floor").GetInt32());
        Assert.Null(empty.NameTranslations);
        Assert.Null(empty.Metadata);
    }

    [Fact]
    public void Json_RoundTripsNamesAndMetadata()
    {
        Assert.Null(AnalyticalJson.WriteNames(null));
        Assert.Equal(/*lang=json,strict*/ """{"it":"Uno"}""", AnalyticalJson.WriteNames(new Dictionary<string, string?> { ["it"] = "Uno" }));
        Assert.Null(AnalyticalJson.ReadNames(null));
        Assert.Null(AnalyticalJson.ReadNames(" "));
        Assert.Null(AnalyticalJson.ReadNames("null"));
        Assert.Equal(["en"], AnalyticalJson.ReadNames(/*lang=json,strict*/ """{"en":"One","fr":null}""")!.Keys);
        Assert.Null(AnalyticalJson.WriteMetadata(null));
        using var document = JsonDocument.Parse("[1,2]");
        Assert.Equal("[1,2]", AnalyticalJson.WriteMetadata(document.RootElement));
        Assert.Null(AnalyticalJson.ReadMetadata(null));
        Assert.Null(AnalyticalJson.ReadMetadata("null"));
        Assert.Equal(JsonValueKind.Array, AnalyticalJson.ReadMetadata("[1]")!.Value.ValueKind);
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData("on", true)]
    [InlineData("yes", true)]
    [InlineData("0", false)]
    [InlineData("false", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Flags_AreReadLikeLaravel(string? text, bool expected) =>
        Assert.Equal(expected, AnalyticalJson.IsOn(text));

    [Fact]
    public async Task Usage_IsFalseWithoutSources_AndTrueWhenAnySourceUsesTheCenter()
    {
        var id = Guid.CreateVersion7();

        Assert.False(await new CenterUsage([]).IsUsedAsync(id, CancellationToken.None));
        Assert.False(await new CenterUsage([new Source(used: false)]).IsUsedAsync(id, CancellationToken.None));
        Assert.True(await new CenterUsage([new Source(used: false), new Source(used: true), new Source(used: true)]).IsUsedAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task Lookups_AskTheRepository()
    {
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        centers.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var lookups = new CenterLookups(centers.Object, new StubProjectLookup());

        Assert.True(await lookups.ExistsAsync(Guid.CreateVersion7(), CancellationToken.None));
        Assert.True(await lookups.CodeTakenAsync("A", exceptId: null, CancellationToken.None));
        Assert.True(await lookups.CodeTakenAsync("A", Guid.CreateVersion7(), CancellationToken.None));
    }

    private static string Code(Action action) => Assert.Throws<FieldRuleViolationException>(action).Code;

    private static AnalyticalCenter Center(string code, AnalyticalCenter? parent = null, bool active = true) => new()
    {
        Code = code,
        Name = code,
        ParentId = parent?.Id,
        IsActive = active,
    };

    private sealed class Source(bool used) : ICenterUsageSource
    {
        public Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken) => Task.FromResult(used);
    }
}
