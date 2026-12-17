// <copyright file="TemplateStructures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Reads, checks and captures template structures.</summary>
public static class TemplateStructures
{
    private const int MaxDepth = 8;
    private const int MaxNodes = 1000;
    private const int LongestSpan = 3650;
    private const decimal MaxAmount = 999_999_999_999m;

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads a structure.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The structure, or null when it is malformed.</returns>
    public static TemplateStructure? Parse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<TemplateStructure>(json, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Serializes a structure.</summary>
    /// <param name="structure">The structure.</param>
    /// <returns>The JSON.</returns>
    public static string Write(TemplateStructure structure) => JsonSerializer.Serialize(structure, Options);

    /// <summary>Checks titles, kinds, ranges, size and links between leaves.</summary>
    /// <param name="structure">The structure.</param>
    /// <returns>A value indicating whether it can be instantiated.</returns>
    public static bool IsValid(TemplateStructure? structure)
    {
        if (structure?.Nodes is not { Count: > 0 } roots)
        {
            return false;
        }

        var refs = new HashSet<string>(StringComparer.Ordinal);
        var count = 0;
        return NodesValid(roots, depth: 1, refs, ref count) && (structure.Dependencies ?? []).All(link => LinkValid(link, refs));
    }

    /// <summary>Counts the nodes of a tree.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <returns>The number.</returns>
    public static int Count(IReadOnlyList<TemplateNode>? nodes) => nodes?.Sum(n => 1 + Count(n.Children)) ?? 0;

    /// <summary>Gets the last day any leaf reaches.</summary>
    /// <param name="nodes">The nodes.</param>
    /// <param name="start">The project start.</param>
    /// <returns>The end.</returns>
    public static DateOnly End(IReadOnlyList<TemplateNode> nodes, DateOnly start)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        var end = start;
        foreach (var node in nodes)
        {
            var candidate = node.Children is { Count: > 0 } children
                ? End(children, start)
                : start.AddDays((node.StartOffsetDays ?? 0) + Span(node));
            if (candidate > end)
            {
                end = candidate;
            }
        }

        return end;
    }

    /// <summary>Gets the days a leaf extends past its first day.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The days.</returns>
    public static int Span(TemplateNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return IsMilestone(node.NodeType) ? 0 : Math.Max(1, node.DurationDays ?? 1) - 1;
    }

    /// <summary>Turns the WBS of a project into a structure.</summary>
    /// <param name="project">The project.</param>
    /// <param name="nodes">The nodes.</param>
    /// <param name="links">The links.</param>
    /// <returns>The structure.</returns>
    public static TemplateStructure Capture(PrjProject project, IReadOnlyList<PrjWbsNode> nodes, IReadOnlyList<PrjWbsDependency> links)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(links);
        var children = nodes.OrderBy(n => n.SortOrder).ToLookup(n => n.ParentNodeId);

        List<TemplateNode> Tree(Guid? parent) => [.. children[parent].Select(node => Template(node, Tree(node.Id), project.PlannedStartDate))];

        return new TemplateStructure(
            Tree(parent: null),
            [.. links.Select(d => new TemplateLink { Predecessor = d.PredecessorNodeId.ToString("D"), Successor = d.SuccessorNodeId.ToString("D"), Type = d.DependencyType, LagDays = d.LagDays })]);
    }

    private static bool IsMilestone(string? type) => string.Equals(type, PrjVocabulary.WbsMilestone, StringComparison.Ordinal);

    private static TemplateNode Template(PrjWbsNode node, List<TemplateNode> children, DateOnly origin)
    {
        var item = new TemplateNode { Ref = node.Id.ToString("D"), Title = node.Title, NodeType = node.NodeType, RequiredRole = node.RequiredRole };
        if (children.Count > 0)
        {
            return item with { Children = children };
        }

        var start = node.StartDate ?? origin;
        var end = node.EndDate ?? start;
        var milestone = IsMilestone(node.NodeType);
        return item with
        {
            StartOffsetDays = Math.Clamp(start.DayNumber - origin.DayNumber, 0, LongestSpan),
            DurationDays = milestone ? 0 : Math.Clamp(end.DayNumber - start.DayNumber + 1, 1, LongestSpan),
            PlannedHours = milestone ? 0m : node.PlannedHours,
            PlannedCost = node.PlannedCost,
            PlannedRevenue = node.PlannedRevenue,
        };
    }

    private static bool NodesValid(IReadOnlyList<TemplateNode> nodes, int depth, HashSet<string> refs, ref int count)
    {
        foreach (var node in nodes)
        {
            if (++count > MaxNodes || node is null || !NodeValid(node))
            {
                return false;
            }

            if (node.Children is { Count: > 0 } children)
            {
                if (depth >= MaxDepth || IsMilestone(node.NodeType) || !NodesValid(children, depth + 1, refs, ref count))
                {
                    return false;
                }
            }
            else if (node.Ref is { } key)
            {
                _ = refs.Add(key);
            }
        }

        return true;
    }

    private static bool LinkValid(TemplateLink? link, HashSet<string> refs) =>
        link is not null
        && Joins(link, refs)
        && WbsDependencyRules.Types.Contains(link.Type ?? "FS", StringComparer.Ordinal)
        && Within(link.LagDays, -LongestSpan, LongestSpan);

    private static bool Joins(TemplateLink link, HashSet<string> refs) =>
        refs.Contains(link.Predecessor ?? string.Empty)
        && refs.Contains(link.Successor ?? string.Empty)
        && !string.Equals(link.Predecessor, link.Successor, StringComparison.Ordinal);

    private static bool Within<T>(T? value, T min, T max)
        where T : struct, IComparable<T> =>
        value is not { } given || (given.CompareTo(min) >= 0 && given.CompareTo(max) <= 0);

    private static bool NodeValid(TemplateNode node) => TextValid(node) && SpanValid(node) && AmountsValid(node);

    private static bool TextValid(TemplateNode node) => TitleValid(node.Title) && (node.RequiredRole?.Length ?? 0) <= 100 && KindValid(node.NodeType);

    private static bool TitleValid(string? title) => !string.IsNullOrWhiteSpace(title) && title.Length <= 255;

    private static bool KindValid(string? type) => type is null || PrjVocabulary.WbsNodeTypes.Contains(type, StringComparer.Ordinal);

    private static bool SpanValid(TemplateNode node) =>
        Within(node.StartOffsetDays, 0, LongestSpan) && Within(node.DurationDays, 0, LongestSpan);

    private static bool AmountsValid(TemplateNode node) =>
        Within(node.PlannedHours, 0m, MaxAmount) && Within(node.PlannedCost, 0m, MaxAmount) && Within(node.PlannedRevenue, 0m, MaxAmount);
}
