// <copyright file="GroupReciprocalEliminator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Phase 1: eliminates the reciprocal balances, books the amounts in transit and the differences.</summary>
public static class GroupReciprocalEliminator
{
    private const string Matched = "matched";
    private const string WithinTolerance = "within_tolerance";
    private const string InTransit = "in_transit";
    private const string Variance = "variance";
    private const string DividendIncome = "ic_dividend_income";

    private static readonly (string First, string Second, bool Transit)[] Pairs =
    [
        ("ic_receivable", "ic_payable", true),
        ("ic_loan_receivable", "ic_loan_payable", false),
        ("ic_interest_income", "ic_interest_expense", false),
        ("ic_revenue", "ic_purchase", false),
        (DividendIncome, "ic_dividend_paid", false),
    ];

    /// <summary>Reconciles and eliminates.</summary>
    /// <param name="input">The run input.</param>
    /// <param name="translations">The translations.</param>
    /// <returns>The journals and the reconciled pairs.</returns>
    public static (IReadOnlyList<GroupJournalDraft> Journals, IReadOnlyList<GroupReconciliationPair> Pairs) Eliminate(GroupEngineInput input, IReadOnlyList<GroupTranslation> translations)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(translations);
        var nodes = input.Nodes.ToDictionary(n => n.Id);
        var lines = translations.ToDictionary(t => t.NodeId, t => t.Lines);
        List<GroupJournalDraft> journals = [];
        List<GroupReconciliationPair> pairs = [];
        foreach (var (first, second, transit) in Pairs)
        {
            var sideA = Collect(translations, first);
            var sideB = Collect(translations, second);
            var keys = sideA.Select(g => g.Key).Union(sideB.Select(g => (g.Key.Counterparty, g.Key.Owner)).Select(k => (Owner: k.Counterparty, Counterparty: k.Owner)))
                .OrderBy(k => k.Owner.ToString("N") + k.Counterparty.ToString("N"), StringComparer.Ordinal);
            foreach (var (a, b) in keys)
            {
                if (!nodes.TryGetValue(a, out var nodeA) || !nodes.TryGetValue(b, out var nodeB))
                {
                    continue;
                }

                var linesA = sideA.TryGetValue((a, b), out var x) ? x : [];
                if (IsAssociateDividend(first, nodeA, nodeB))
                {
                    AddIfAny(journals, AssociateDividend(nodeA, nodeB, linesA));
                    continue;
                }

                if (nodeA.Share == 0m || nodeB.Share == 0m)
                {
                    continue;
                }

                var linesB = sideB.TryGetValue((b, a), out var y) ? y : [];
                var (pair, journal) = Pair(new Sides(first, second, transit, nodeA, nodeB, linesA, linesB), lines, input);
                pairs.Add(pair);
                AddIfAny(journals, journal);
            }
        }

        return (journals, pairs);
    }

    private static bool IsAssociateDividend(string tag, GroupNodeInfo investor, GroupNodeInfo associate) =>
        string.Equals(tag, DividendIncome, StringComparison.Ordinal) && IsAtEquity(associate) && !IsAtEquity(investor);

    private static bool IsAtEquity(GroupNodeInfo node) => string.Equals(node.Method, GroupConsolidationVocabulary.MethodEquity, StringComparison.Ordinal);

    private static void AddIfAny(List<GroupJournalDraft> journals, GroupJournalDraft? journal)
    {
        if (journal is { IsEmpty: false })
        {
            journals.Add(journal);
        }
    }

    private static Dictionary<(Guid Owner, Guid Counterparty), List<GroupTranslatedLine>> Collect(IReadOnlyList<GroupTranslation> translations, string tag) =>
        translations
            .SelectMany(t => t.Lines
                .Where(l => string.Equals(l.IcTag, tag, StringComparison.Ordinal) && l.CounterpartyNodeId is { } c && c != t.NodeId)
                .Select(l => (Owner: t.NodeId, Line: l)))
            .GroupBy(r => (r.Owner, r.Line.CounterpartyNodeId!.Value))
            .ToDictionary(g => (g.Key.Owner, g.Key.Value), g => g.Select(r => r.Line).ToList());

    private static (GroupReconciliationPair Pair, GroupJournalDraft? Journal) Pair(Sides sides, Dictionary<Guid, IReadOnlyList<GroupTranslatedLine>> all, GroupEngineInput input)
    {
        List<GroupJournalLineDraft> journal = [];
        var signedA = EliminateSide(sides.LinesA, sides.NodeA, sides.NodeB.Id, journal);
        var signedB = EliminateSide(sides.LinesB, sides.NodeB, sides.NodeA.Id, journal);
        var plug = signedA + signedB;
        var transit = 0m;
        var residual = Math.Abs(plug);
        var status = Matched;
        if (plug != 0m)
        {
            if (sides.Transit && plug > 0m)
            {
                var booked = TransitAmount(all, sides.NodeA.Id, sides.NodeB.Id, Math.Min(sides.NodeA.Share, sides.NodeB.Share));
                transit = Math.Min(booked, Math.Abs(plug));
            }

            residual = Math.Abs(plug) - transit;
            status = Classify(transit, residual, input.FxTolerance, input.InTransitTolerance);
            BookPlug(sides, journal, signedA, signedB, transit, residual, string.Equals(status, Variance, StringComparison.Ordinal));
        }

        var isVariance = string.Equals(status, Variance, StringComparison.Ordinal);
        var pair = new GroupReconciliationPair
        {
            Kind = sides.First,
            NodeAId = sides.NodeA.Id,
            NodeBId = sides.NodeB.Id,
            NodeAName = sides.NodeA.Name,
            NodeBName = sides.NodeB.Name,
            AmountA = Math.Abs(signedA),
            AmountB = Math.Abs(signedB),
            Difference = Math.Abs(signedA) - Math.Abs(signedB),
            InTransit = transit,
            FxDifference = string.Equals(status, WithinTolerance, StringComparison.Ordinal) || string.Equals(status, InTransit, StringComparison.Ordinal) ? residual : 0m,
            Residual = isVariance ? residual : 0m,
            Status = status,
        };
        var draft = new GroupJournalDraft
        {
            Phase = plug == 0m ? "phase_1_reciprocal" : "phase_1_in_transit_fx",
            DescriptionKey = "RECIPROCAL",
            Parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["tag"] = sides.First, ["reciprocal"] = sides.Second, ["a"] = sides.NodeA.Name, ["b"] = sides.NodeB.Name },
            NodeId = sides.NodeA.Id,
            Lines = journal,
        };
        return (pair, draft);
    }

    private static void BookPlug(Sides sides, List<GroupJournalLineDraft> journal, decimal signedA, decimal signedB, decimal transit, decimal residual, bool variance)
    {
        var sign = signedA + signedB > 0m ? 1m : -1m;
        if (transit > 0m)
        {
            journal.Add(new GroupJournalLineDraft
            {
                AccountCode = GroupAccounts.GoodsInTransit,
                NodeId = sides.NodeB.Id,
                Amount = transit * sign,
                CounterpartyNodeId = sides.NodeA.Id,
                Formula = "in transit " + GroupMath.Text(transit),
                SourceRef = "memo:" + GroupAccounts.InTransitTag,
            });
        }

        if (residual > 0m)
        {
            journal.Add(new GroupJournalLineDraft
            {
                AccountCode = GroupAccounts.EliminationDifference,
                NodeId = sides.NodeB.Id,
                Amount = residual * sign,
                CounterpartyNodeId = sides.NodeA.Id,
                Formula = string.Create(CultureInfo.InvariantCulture, $"{sides.NodeA.Name} {Math.Abs(signedA):0.0000} - {sides.NodeB.Name} {Math.Abs(signedB):0.0000} = {Math.Abs(signedA + signedB):0.0000}"),
                IsVariance = variance,
            });
        }
    }

    private static string Classify(decimal transit, decimal residual, decimal fxTolerance, decimal inTransitTolerance)
    {
        var hasTransit = transit > 0m;
        if (residual == 0m)
        {
            return hasTransit ? InTransit : Matched;
        }

        var tolerated = residual <= fxTolerance || (hasTransit && residual <= inTransitTolerance);
        return (tolerated, hasTransit) switch
        {
            (false, _) => Variance,
            (true, true) => InTransit,
            (true, false) => WithinTolerance,
        };
    }

    private static decimal EliminateSide(List<GroupTranslatedLine> lines, GroupNodeInfo node, Guid counterparty, List<GroupJournalLineDraft> journal)
    {
        var total = 0m;
        foreach (var group in lines.GroupBy(l => l.GroupCode, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var scaled = GroupMath.Round(group.Sum(l => l.Translated) * node.Share);
            var rate = group.First().Rate;
            total += scaled;
            journal.Add(new GroupJournalLineDraft
            {
                AccountCode = group.Key,
                NodeId = node.Id,
                Amount = -scaled,
                CounterpartyNodeId = counterparty,
                FxRate = rate,
                Formula = string.Create(CultureInfo.InvariantCulture, $"{group.Sum(l => l.Local):0.0000} x {rate:0.00000000} (rate) x {node.Share:0.000000} (share)"),
            });
        }

        return total;
    }

    private static decimal TransitAmount(Dictionary<Guid, IReadOnlyList<GroupTranslatedLine>> all, Guid a, Guid b, decimal factor)
    {
        var total = new[] { (Owner: a, Other: b), (Owner: b, Other: a) }
            .Sum(p => all.TryGetValue(p.Owner, out var lines)
                ? lines.Where(l => l.IsMemo && l.CounterpartyNodeId == p.Other).Sum(l => Math.Abs(l.Translated))
                : 0m);
        return GroupMath.Round(total * factor);
    }

    private static GroupJournalDraft? AssociateDividend(GroupNodeInfo investor, GroupNodeInfo associate, List<GroupTranslatedLine> lines)
    {
        List<GroupJournalLineDraft> journal = [];
        var total = 0m;
        foreach (var group in lines.GroupBy(l => l.GroupCode, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var scaled = GroupMath.Round(group.Sum(l => l.Translated) * investor.Share);
            total += scaled;
            journal.Add(new GroupJournalLineDraft { AccountCode = group.Key, NodeId = investor.Id, Amount = -scaled, CounterpartyNodeId = associate.Id, Formula = "dividend income of the associate" });
        }

        if (total == 0m)
        {
            return null;
        }

        journal.Add(new GroupJournalLineDraft
        {
            AccountCode = GroupAccounts.InvestmentAssociates,
            NodeId = investor.Id,
            Amount = total,
            CounterpartyNodeId = associate.Id,
            Formula = "dividend reduces the carrying value of the associate",
        });
        return new GroupJournalDraft
        {
            Phase = "phase_1_reciprocal",
            DescriptionKey = "ASSOCIATE_DIVIDEND",
            Parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = investor.Name, ["b"] = associate.Name },
            NodeId = investor.Id,
            Lines = journal,
        };
    }

    private sealed record Sides(string First, string Second, bool Transit, GroupNodeInfo NodeA, GroupNodeInfo NodeB, List<GroupTranslatedLine> LinesA, List<GroupTranslatedLine> LinesB);
}
