// <copyright file="MrpPeggingBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Walks the pegging graph of a run.</summary>
public static class MrpPeggingBuilder
{
    private const int MaxDepth = 64;

    /// <summary>Builds the tree of a proposal.</summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="run">The proposals of the run by identifier.</param>
    /// <param name="items">The items by identifier.</param>
    /// <returns>The tree.</returns>
    public static MrpPeggingTreeDto Build(MrpActionProposal proposal, IReadOnlyDictionary<string, MrpActionProposal> run, IReadOnlyDictionary<Guid, ManufacturingItem> items)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(items);
        var children = run.Values
            .SelectMany(p => p.Pegging.Where(IsProposal).Select(peg => (Parent: peg.Id, Child: p)))
            .ToLookup(r => r.Parent, r => r.Child, StringComparer.Ordinal);
        var roots = new List<MrpPeg>();
        var path = new HashSet<Guid> { proposal.Id };
        return new MrpPeggingTreeDto
        {
            Proposal = Summary(proposal, items),
            Upstream = Up(proposal, (run, items), path, roots),
            Downstream = Down(proposal, children, items, path),
            RootDemands = [.. roots.GroupBy(r => (r.Type, r.Id)).Select(g => new MrpPeg(g.Key.Type, g.Key.Id, g.Sum(r => r.Quantity)))],
        };
    }

    private static bool IsProposal(MrpPeg peg) => string.Equals(peg.Type, MrpVocabulary.DemandProposal, StringComparison.Ordinal);

    private static MrpPeggingProposalDto Summary(MrpActionProposal proposal, IReadOnlyDictionary<Guid, ManufacturingItem> items)
    {
        var item = items.GetValueOrDefault(proposal.ItemId);
        return new MrpPeggingProposalDto
        {
            Id = proposal.Id,
            ItemId = proposal.ItemId,
            ItemCode = item?.ItemCode,
            ItemName = item?.Name,
            ProposalType = proposal.ProposalType,
            Status = proposal.Status,
            Quantity = proposal.SuggestedOrderQty,
            NeedByDate = proposal.NeedByDate,
        };
    }

    private static List<MrpPeggingDemandDto> Up(MrpActionProposal proposal, (IReadOnlyDictionary<string, MrpActionProposal> Run, IReadOnlyDictionary<Guid, ManufacturingItem> Items) data, HashSet<Guid> path, List<MrpPeg> roots)
    {
        var result = new List<MrpPeggingDemandDto>();
        foreach (var peg in proposal.Pegging)
        {
            var demand = new MrpPeggingDemandDto { Type = peg.Type, Id = peg.Id, Quantity = peg.Quantity };
            if (IsProposal(peg) && data.Run.TryGetValue(peg.Id, out var parent) && path.Count <= MaxDepth && path.Add(parent.Id))
            {
                demand = demand with { Proposal = Summary(parent, data.Items), Upstream = Up(parent, data, path, roots) };
                _ = path.Remove(parent.Id);
            }
            else if (!IsProposal(peg))
            {
                roots.Add(peg);
            }

            result.Add(demand);
        }

        return result;
    }

    private static List<MrpPeggingProposalDto> Down(MrpActionProposal proposal, ILookup<string, MrpActionProposal> children, IReadOnlyDictionary<Guid, ManufacturingItem> items, HashSet<Guid> path)
    {
        var result = new List<MrpPeggingProposalDto>();
        foreach (var child in children[proposal.Id.ToString()].DistinctBy(c => c.Id))
        {
            if (path.Count > MaxDepth || !path.Add(child.Id))
            {
                continue;
            }

            result.Add(Summary(child, items) with { Children = Down(child, children, items, path) });
            _ = path.Remove(child.Id);
        }

        return result;
    }
}
