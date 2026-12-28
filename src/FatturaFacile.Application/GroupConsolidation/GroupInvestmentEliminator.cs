// <copyright file="GroupInvestmentEliminator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Phase 3: investments against equity, goodwill, non-controlling interests and the equity method.</summary>
public static class GroupInvestmentEliminator
{
    private const string Goodwill = "goodwill";
    private const string Badwill = "badwill";
    private const string None = "none";
    private const string Equity = "equity";

    /// <summary>Eliminates the investments.</summary>
    /// <param name="input">The run input.</param>
    /// <param name="translations">The translations.</param>
    /// <returns>The journals, the schedules and the totals of goodwill and non-controlling interests.</returns>
    public static (IReadOnlyList<GroupJournalDraft> Journals, IReadOnlyDictionary<Guid, GroupGoodwillPlan> Schedules, decimal Goodwill, decimal Nci) Eliminate(
        GroupEngineInput input, IReadOnlyList<GroupTranslation> translations)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(translations);
        var nodes = input.Nodes.ToDictionary(n => n.Id);
        var byNode = translations.ToDictionary(t => t.NodeId);
        var books = new Books();
        foreach (var node in input.Nodes)
        {
            if (node.ParentId is { } parentId && nodes.TryGetValue(parentId, out var parent) && byNode.TryGetValue(node.Id, out var translation))
            {
                Process(books, input, node, parent, translation);
            }
        }

        return (books.Journals, books.Schedules, books.GoodwillTotal, books.Nci);
    }

    private static bool IsAtEquity(GroupNodeInfo node) => string.Equals(node.Method, GroupConsolidationVocabulary.MethodEquity, StringComparison.Ordinal);

    private static bool IsFull(GroupNodeInfo node) => string.Equals(node.Method, GroupConsolidationVocabulary.MethodFull, StringComparison.Ordinal);

    private static void Process(Books books, GroupEngineInput input, GroupNodeInfo node, GroupNodeInfo parent, GroupTranslation translation)
    {
        var atEquity = IsAtEquity(node);
        var first = FirstConsolidation(node, translation);
        var plan = new GroupGoodwillPlan { Kind = None, InitialDifference = 0m, FairValueStepUp = first.StepUp, Rows = [] };
        if (first.HasAcquisition)
        {
            var difference = atEquity ? first.EquityMethodDifference : first.Difference;
            var kind = difference < 0m ? Badwill : Goodwill;
            plan = plan with
            {
                Kind = difference == 0m ? None : kind,
                InitialDifference = Math.Abs(difference),
                Rows = GroupGoodwillScheduler.Schedule(Math.Abs(difference), node, input.FiscalYear, input.Impairments),
            };
            if (!atEquity)
            {
                books.Add(EquityInvestment(node, parent, translation, first));
                books.GoodwillTotal += Math.Max(0m, difference);
            }
        }

        books.Schedules[node.Id] = plan;
        books.Add(Amortization(node, parent, plan, input.FiscalYear));
        if (atEquity)
        {
            books.Add(EquityMethodResult(node, translation));
            return;
        }

        if (IsFull(node) && node.NciPct > 0m)
        {
            var (journal, amount) = MinorityInterest(node, translation, first.BookEquity);
            books.Add(journal);
            books.Nci += amount + (first.HasAcquisition ? first.NciAtAcquisition : 0m);
        }
    }

    private static GroupFirstConsolidation FirstConsolidation(GroupNodeInfo node, GroupTranslation translation)
    {
        var bookEquity = GroupMath.Round(node.NetEquityAtAcquisition * translation.Rates.Historical);
        var stepUp = GroupMath.Round(node.FairValueStepUp);
        var dtl = GroupMath.PercentOf(stepUp, node.TaxRatePct);
        var fairValueEquity = bookEquity + stepUp - dtl;
        var directFactor = node.DirectPct > 0m ? node.EffectivePct / node.DirectPct : 1m;
        var cost = GroupMath.Round(node.AcquisitionCost * directFactor);
        var groupShare = node.EffectivePct / 100m;
        var full = IsFull(node);
        var nci = full ? GroupMath.PercentOf(fairValueEquity, node.NciPct) : 0m;
        var scale = full ? 1m : groupShare;
        return new GroupFirstConsolidation
        {
            HasAcquisition = node.AcquisitionCost > 0m || bookEquity != 0m,
            BookEquity = bookEquity,
            StepUp = stepUp,
            Dtl = dtl,
            FairValueEquity = fairValueEquity,
            Cost = cost,
            NciAtAcquisition = nci,
            Difference = cost + nci + GroupMath.Round(dtl * scale) - GroupMath.Round(bookEquity * scale) - GroupMath.Round(stepUp * scale),
            EquityMethodDifference = cost - GroupMath.Round(fairValueEquity * groupShare),
        };
    }

    private static GroupJournalLineDraft Line(GroupNodeInfo node, string account, decimal amount, Guid? counterparty, string? formula, Guid? owner = null) => new()
    {
        AccountCode = account,
        NodeId = owner ?? node.Id,
        Amount = amount,
        CounterpartyNodeId = counterparty,
        Formula = formula,
        SourceRef = "node:" + node.Id.ToString(),
    };

    private static GroupJournalDraft Journal(GroupNodeInfo node, string phase, string key, Dictionary<string, string> parameters, IReadOnlyList<GroupJournalLineDraft> lines) =>
        new() { Phase = phase, DescriptionKey = key, Parameters = parameters, NodeId = node.Id, Lines = lines };

    private static GroupJournalDraft EquityInvestment(GroupNodeInfo node, GroupNodeInfo parent, GroupTranslation translation, GroupFirstConsolidation first)
    {
        var full = IsFull(node);
        var scale = full ? 1m : node.EffectivePct / 100m;
        var stepUp = GroupMath.Round(first.StepUp * scale);
        List<GroupJournalLineDraft> lines =
        [
            Line(node, GroupAccounts.InvestmentSubsidiaries, -first.Cost, node.Id, "carrying value of the investment", parent.Id),
        ];
        lines.AddRange(AllocateEquity(translation, GroupMath.Round(first.BookEquity * scale))
            .Select(p => Line(node, p.Account, p.Amount, parent.Id, "acquired equity at the historical rate") with { FxRate = translation.Rates.Historical }));
        if (stepUp > 0m)
        {
            lines.Add(Line(node, GroupAccounts.FairValueStepUp, stepUp, parent.Id, "fair value step-up of the acquired assets"));
            lines.Add(Line(node, GroupAccounts.DeferredTaxLiabilities, -GroupMath.Round(first.Dtl * scale), parent.Id, GroupMath.Text(stepUp) + " x " + GroupMath.Text(node.TaxRatePct) + "%"));
        }

        if (full && first.NciAtAcquisition > 0m)
        {
            lines.Add(Line(node, GroupAccounts.NciEquity, -first.NciAtAcquisition, parent.Id, GroupMath.Percent(node.NciPct) + "% x fair value equity"));
        }

        if (first.Difference != 0m)
        {
            var account = first.Difference > 0m ? GroupAccounts.Goodwill : GroupAccounts.ConsolidationReserve;
            var formula = string.Create(CultureInfo.InvariantCulture, $"cost {first.Cost:0.0000} - {node.EffectivePct:0.00}% x fair value equity {first.FairValueEquity:0.0000} = {first.Difference:0.0000}");
            lines.Add(Line(node, account, first.Difference, parent.Id, formula));
        }

        var parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["subsidiary"] = node.Name, ["parent"] = parent.Name };
        return Journal(node, "phase_3_equity_investment", "EQUITY_INVESTMENT", parameters, lines);
    }

    private static IEnumerable<(string Account, decimal Amount)> AllocateEquity(GroupTranslation translation, decimal amount)
    {
        List<(string Account, decimal Balance)> accounts =
        [
            .. translation.Lines
                .Where(l => string.Equals(l.Nature, Equity, StringComparison.Ordinal) && !l.IsMemo
                    && l.GroupCode is not (GroupAccounts.Cta or GroupAccounts.NciEquity or GroupAccounts.ConsolidationReserve))
                .GroupBy(l => l.GroupCode, StringComparer.Ordinal)
                .Select(g => (Account: g.Key, Balance: -g.Sum(l => l.Translated)))
                .Where(p => p.Balance > 0m)
                .OrderBy(p => p.Account, StringComparer.Ordinal),
        ];
        var total = accounts.Sum(p => p.Balance);
        if (total <= 0m)
        {
            return [(GroupAccounts.ShareCapital, amount)];
        }

        var remaining = amount;
        List<(string Account, decimal Amount)> allocation = [];
        for (var index = 0; index < accounts.Count; index++)
        {
            var part = index == accounts.Count - 1 ? remaining : GroupMath.Round(amount * accounts[index].Balance / total);
            allocation.Add((accounts[index].Account, part));
            remaining -= part;
        }

        return allocation;
    }

    private static GroupJournalDraft? Amortization(GroupNodeInfo node, GroupNodeInfo parent, GroupGoodwillPlan plan, int fiscalYear)
    {
        if (plan.Rows.Count == 0 || string.Equals(plan.Kind, None, StringComparison.Ordinal))
        {
            return null;
        }

        var prior = plan.Rows.Where(r => r.FiscalYear < fiscalYear).Sum(r => r.Amortization + r.Impairment);
        var current = plan.Rows.FirstOrDefault(r => r.FiscalYear == fiscalYear);
        var lines = (IsAtEquity(node), string.Equals(plan.Kind, Goodwill, StringComparison.Ordinal)) switch
        {
            (true, _) => CarryingValueLines(node, parent, current, prior),
            (false, true) => GoodwillLines(node, parent, plan, current, prior),
            (false, false) => BadwillLines(node, parent, plan, current, prior),
        };
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["subsidiary"] = node.Name, ["kind"] = plan.Kind };
        return lines.Count == 0 ? null : Journal(node, "phase_3_goodwill_amortization", "GOODWILL_AMORTIZATION", parameters, lines);
    }

    private static void Pair(List<GroupJournalLineDraft> lines, GroupNodeInfo node, GroupNodeInfo parent, string debit, string credit, decimal amount, string? formula)
    {
        if (amount > 0m)
        {
            lines.Add(Line(node, debit, amount, parent.Id, formula));
            lines.Add(Line(node, credit, -amount, parent.Id, formula: null));
        }
    }

    private static string YearsFormula(GroupNodeInfo node, GroupGoodwillPlan plan) =>
        string.Create(CultureInfo.InvariantCulture, $"{plan.InitialDifference:0.0000} / {node.GoodwillYears ?? 5} years");

    private static List<GroupJournalLineDraft> GoodwillLines(GroupNodeInfo node, GroupNodeInfo parent, GroupGoodwillPlan plan, GroupGoodwillRow? current, decimal prior)
    {
        List<GroupJournalLineDraft> lines = [];
        const string Contra = GroupAccounts.AccumulatedGoodwillAmortization;
        Pair(lines, node, parent, GroupAccounts.GoodwillAmortization, Contra, current?.Amortization ?? 0m, YearsFormula(node, plan));
        Pair(lines, node, parent, GroupAccounts.GoodwillImpairment, Contra, current?.Impairment ?? 0m, "impairment test (IFRS 3 / OIC 17 / FER 30)");
        Pair(lines, node, parent, GroupAccounts.RetainedEarnings, Contra, prior, "amortization of the previous years");
        return lines;
    }

    private static List<GroupJournalLineDraft> BadwillLines(GroupNodeInfo node, GroupNodeInfo parent, GroupGoodwillPlan plan, GroupGoodwillRow? current, decimal prior)
    {
        List<GroupJournalLineDraft> lines = [];
        var release = (current?.Amortization ?? 0m) + (current?.Impairment ?? 0m);
        Pair(lines, node, parent, GroupAccounts.ConsolidationReserve, GroupAccounts.ConsolidationReserveRelease, release, YearsFormula(node, plan));
        Pair(lines, node, parent, GroupAccounts.ConsolidationReserve, GroupAccounts.RetainedEarnings, prior, "release of the previous years");
        return lines;
    }

    private static List<GroupJournalLineDraft> CarryingValueLines(GroupNodeInfo node, GroupNodeInfo parent, GroupGoodwillRow? current, decimal prior)
    {
        List<GroupJournalLineDraft> lines = [];
        var amount = (current?.Amortization ?? 0m) + (current?.Impairment ?? 0m);
        Pair(lines, node, parent, GroupAccounts.EquityMethodIncome, GroupAccounts.InvestmentAssociates, amount, "goodwill embedded in the investment");
        Pair(lines, node, parent, GroupAccounts.RetainedEarnings, GroupAccounts.InvestmentAssociates, prior, "amortization of the previous years");
        return lines;
    }

    private static GroupJournalDraft? EquityMethodResult(GroupNodeInfo node, GroupTranslation translation)
    {
        var share = GroupMath.PercentOf(translation.NetIncome, node.EffectivePct);
        var cta = GroupMath.PercentOf(translation.Cta, node.EffectivePct);
        List<GroupJournalLineDraft> lines = [];
        if (share != 0m)
        {
            var formula = GroupMath.Percent(node.EffectivePct) + "% x result " + GroupMath.Text(translation.NetIncome);
            lines.Add(Line(node, GroupAccounts.InvestmentAssociates, share, node.ParentId, formula));
            lines.Add(Line(node, GroupAccounts.EquityMethodIncome, -share, node.ParentId, formula));
        }

        if (cta != 0m)
        {
            var formula = GroupMath.Percent(node.EffectivePct) + "% x CTA " + GroupMath.Text(translation.Cta);
            lines.Add(Line(node, GroupAccounts.InvestmentAssociates, cta, node.ParentId, formula));
            lines.Add(Line(node, GroupAccounts.Cta, -cta, node.ParentId, formula));
        }

        var parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["associate"] = node.Name };
        return lines.Count == 0 ? null : Journal(node, "phase_3_equity_investment", "EQUITY_METHOD", parameters, lines);
    }

    private static (GroupJournalDraft? Journal, decimal Amount) MinorityInterest(GroupNodeInfo node, GroupTranslation translation, decimal bookEquity)
    {
        var equity = -translation.Lines
            .Where(l => string.Equals(l.Nature, Equity, StringComparison.Ordinal) && !l.IsMemo && l.GroupCode is not (GroupAccounts.Cta or GroupAccounts.NciEquity))
            .Sum(l => l.Translated);
        var postAcquisition = equity - bookEquity;
        var reserves = GroupMath.PercentOf(postAcquisition, node.NciPct);
        var cta = GroupMath.PercentOf(translation.Cta, node.NciPct);
        var result = GroupMath.PercentOf(translation.NetIncome, node.NciPct);
        var total = reserves + cta + result;
        if (total == 0m)
        {
            return (null, 0m);
        }

        var percent = GroupMath.Percent(node.NciPct);
        List<GroupJournalLineDraft> lines = [];
        AddNonZero(lines, node, GroupAccounts.RetainedEarnings, reserves, percent + "% x post-acquisition reserves " + GroupMath.Text(postAcquisition));
        AddNonZero(lines, node, GroupAccounts.Cta, cta, percent + "% x CTA " + GroupMath.Text(translation.Cta));
        AddNonZero(lines, node, GroupAccounts.NciResultAllocation, result, percent + "% x result " + GroupMath.Text(translation.NetIncome));
        lines.Add(Line(node, GroupAccounts.NciEquity, -total, node.ParentId, formula: null));
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal) { ["subsidiary"] = node.Name, ["nci"] = percent };
        return (Journal(node, "phase_3_minority_interest", "MINORITY_INTEREST", parameters, lines), total);
    }

    private static void AddNonZero(List<GroupJournalLineDraft> lines, GroupNodeInfo node, string account, decimal amount, string formula)
    {
        if (amount != 0m)
        {
            lines.Add(Line(node, account, amount, node.ParentId, formula));
        }
    }

    private sealed class Books
    {
        public List<GroupJournalDraft> Journals { get; } = [];

        public Dictionary<Guid, GroupGoodwillPlan> Schedules { get; } = [];

        public decimal GoodwillTotal { get; set; }

        public decimal Nci { get; set; }

        public void Add(GroupJournalDraft? journal)
        {
            if (journal is { IsEmpty: false })
            {
                Journals.Add(journal);
            }
        }
    }
}
