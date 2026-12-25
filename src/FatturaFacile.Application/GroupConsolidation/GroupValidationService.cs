// <copyright file="GroupValidationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Loads what a run reads and checks it before the eliminations.</summary>
/// <param name="nodes">The entities.</param>
/// <param name="packages">The packages.</param>
/// <param name="lines">The package rows.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="lots">The lots with unrealized profit.</param>
/// <param name="schedules">The goodwill schedules, which carry the recorded write-downs.</param>
public sealed class GroupValidationService(
    IRepository<OwnershipNode> nodes,
    IRepository<ReportingPackage> packages,
    IRepository<ReportingPackageLine> lines,
    IRepository<PerimeterExchangeRate> rates,
    IRepository<InventoryProfitLot> lots,
    IRepository<GoodwillSchedule> schedules)
{
    /// <summary>The severity that blocks a run.</summary>
    public const string Error = "error";

    private const string Warning = "warning";

    /// <summary>Checks a perimeter.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The checks and the input of the engine.</returns>
    public Task<(ConsolidationValidationDto Report, GroupEngineInput Input)> CheckAsync(GroupPerimeter perimeter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        return CheckCoreAsync(perimeter, cancellationToken);
    }

    private static ConsolidationCheckDto Check(string code, string severity, bool ok, Guid? nodeId = null, params (string Name, object? Value)[] parameters) => new()
    {
        Code = code,
        Severity = severity,
        Ok = ok,
        NodeId = nodeId,
        Params = parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal),
    };

    private static IReadOnlyList<GroupTrialLine> TrialBalance(IEnumerable<ReportingPackageLine> rows) =>
    [
        .. rows.OrderBy(l => l.LineNo).Select(l => new GroupTrialLine
        {
            AccountCode = l.AccountCode,
            GroupCode = l.GroupAccountCode,
            Nature = l.Nature,
            Balance = l.Balance,
            Opening = l.OpeningBalance,
            CounterpartyNodeId = l.CounterpartyNodeId,
            IcTag = l.IcTag,
        }),
    ];

    private static ConsolidationCheckDto VarianceCheck(GroupReconciliationPair pair) => Check(
        "reciprocal_variance",
        Warning,
        ok: false,
        pair.NodeAId,
        ("kind", pair.Kind),
        ("a", pair.NodeAName),
        ("b", pair.NodeBName),
        ("residual", GroupMath.Text(pair.Residual)));

    private static void TreeChecks(List<ConsolidationCheckDto> checks, IReadOnlyList<OwnershipNode> rows, OwnershipTree tree)
    {
        checks.Add(Check("holding_present", Error, rows.Count > 0 && rows.Where(n => n.ParentNodeId is null).Take(2).Count() == 1));
        var issues = tree.Issues().Where(i => !string.Equals(i.Code, "missing_holding", StringComparison.Ordinal)).ToList();
        checks.Add(Check("ownership_tree", Error, issues.Count == 0));
        checks.AddRange(issues.Select(i => new ConsolidationCheckDto { Code = i.Code, Severity = Error, Ok = false, NodeId = i.NodeId, Params = i.Params }));
        foreach (var node in rows.Where(n => n.ParentNodeId is not null))
        {
            var effective = tree.Effective(node.Id);
            if (effective < 20m)
            {
                checks.Add(Check("below_significant_influence", Warning, ok: false, node.Id, ("effective", GroupMath.Text(effective))));
            }
        }
    }

    private static string Suggested(OwnershipNode node, Dictionary<Guid, OwnershipNode> byId, decimal effective)
    {
        var seen = new HashSet<Guid>();
        var current = node;
        while (current.ParentNodeId is { } parent && seen.Add(current.Id))
        {
            if (current.DirectOwnershipPct <= 50m || !byId.TryGetValue(parent, out var next))
            {
                return effective >= 20m ? GroupConsolidationVocabulary.MethodEquity : GroupConsolidationVocabulary.MethodProportional;
            }

            current = next;
        }

        return GroupConsolidationVocabulary.MethodFull;
    }

    private static void NodeChecks(
        List<ConsolidationCheckDto> checks,
        GroupPerimeter perimeter,
        IReadOnlyList<OwnershipNode> rows,
        OwnershipTree tree,
        Dictionary<Guid, ReportingPackage> present,
        ILookup<Guid, ReportingPackageLine> rowsByPackage)
    {
        var byId = rows.ToDictionary(n => n.Id);
        var start = checks.Count;
        foreach (var node in rows)
        {
            var package = present.GetValueOrDefault(node.Id);
            if (package is null)
            {
                checks.Add(Check("package_present", Error, ok: false, node.Id, ("node", node.Name)));
            }
            else
            {
                if (!package.IsBalanced)
                {
                    checks.Add(Check("package_balanced", Error, ok: false, node.Id, ("node", node.Name)));
                }

                var untagged = rowsByPackage[package.Id].Count(l => l.IcTag is not null && l.CounterpartyNodeId is null);
                if (untagged > 0)
                {
                    checks.Add(Check("ic_counterparty", Warning, ok: false, node.Id, ("node", node.Name), ("lines", untagged)));
                }
            }

            if (node.ParentNodeId is not null)
            {
                SubsidiaryChecks(checks, perimeter, node, Suggested(node, byId, tree.Effective(node.Id)));
            }
        }

        var found = checks.Skip(start).Select(c => c.Code).ToHashSet(StringComparer.Ordinal);
        foreach (var (code, severity) in new[] { ("package_present", Error), ("package_balanced", Error), ("goodwill_policy", Error), ("acquisition_data", Warning), ("method_mismatch", Warning), ("ic_counterparty", Warning) })
        {
            checks.Add(Check(code, severity, !found.Contains(code)));
        }
    }

    private static void SubsidiaryChecks(List<ConsolidationCheckDto> checks, GroupPerimeter perimeter, OwnershipNode node, string suggested)
    {
        if (!string.Equals(node.ConsolidationMethod, suggested, StringComparison.Ordinal))
        {
            checks.Add(Check("method_mismatch", Warning, ok: false, node.Id, ("node", node.Name), ("method", node.ConsolidationMethod), ("suggested", suggested)));
        }

        if (!string.Equals(node.ConsolidationMethod, GroupConsolidationVocabulary.MethodEquity, StringComparison.Ordinal)
            && string.Equals(node.GoodwillPolicy, GroupConsolidationVocabulary.GoodwillAmortize, StringComparison.Ordinal))
        {
            if (string.Equals(perimeter.AccountingStandard, "ifrs_10", StringComparison.Ordinal))
            {
                checks.Add(Check("goodwill_policy", Error, ok: false, node.Id, ("node", node.Name), ("standard", perimeter.AccountingStandard)));
            }
            else if (node.GoodwillAmortizationYears is not (>= 5 and <= 10))
            {
                checks.Add(Check("goodwill_years", Error, ok: false, node.Id, ("node", node.Name)));
            }
        }

        if (node.AcquisitionDate is null || (node.AcquisitionCost <= 0m && node.NetEquityAtAcquisition == 0m))
        {
            checks.Add(Check("acquisition_data", Warning, ok: false, node.Id, ("node", node.Name)));
        }
    }

    private static GroupRates? RatesOf(OwnershipNode node, string presentation, IReadOnlyList<PerimeterExchangeRate> all)
    {
        if (string.Equals(node.FunctionalCurrency, presentation, StringComparison.Ordinal))
        {
            return GroupRates.Identity;
        }

        decimal? Find(string type, Guid? nodeId) => all
            .FirstOrDefault(r => r.NodeId == nodeId && string.Equals(r.Currency, node.FunctionalCurrency, StringComparison.Ordinal) && string.Equals(r.RateType, type, StringComparison.Ordinal))?.Rate;

        var closing = Find("closing", nodeId: null);
        var average = Find("average", nodeId: null);
        var historical = Find(GroupConsolidationVocabulary.RateHistorical, node.Id) ?? Find(GroupConsolidationVocabulary.RateHistorical, nodeId: null);
        return closing is null || average is null || historical is null
            ? null
            : new GroupRates { Closing = closing.Value, Average = average.Value, Historical = historical.Value, Opening = Find("opening", nodeId: null) };
    }

    private static GroupNodeInfo Info(OwnershipNode node, OwnershipTree tree)
    {
        var effective = tree.Effective(node.Id);
        return new GroupNodeInfo
        {
            Id = node.Id,
            Name = node.Name,
            ParentId = node.ParentNodeId,
            Currency = node.FunctionalCurrency,
            DirectPct = node.DirectOwnershipPct,
            EffectivePct = effective,
            NciPct = Math.Max(0m, 100m - effective),
            Method = node.ConsolidationMethod,
            AcquisitionDate = node.AcquisitionDate,
            AcquisitionCost = node.AcquisitionCost,
            NetEquityAtAcquisition = node.NetEquityAtAcquisition,
            FairValueStepUp = node.FairValueStepup,
            GoodwillPolicy = node.GoodwillPolicy,
            GoodwillYears = node.GoodwillAmortizationYears,
            TaxRatePct = node.TaxRatePct,
        };
    }

    private async Task<(ConsolidationValidationDto Report, GroupEngineInput Input)> CheckCoreAsync(GroupPerimeter perimeter, CancellationToken cancellationToken)
    {
        List<OwnershipNode> rows = [.. (await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).OrderBy(n => n.Code, StringComparer.Ordinal)];
        var tree = new OwnershipTree(rows);
        var present = (await packages.ListAsync(p => p.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.NodeId)
            .ToDictionary(g => g.Key, g => g.MaxBy(p => p.ImportedAt)!);
        var rowsByPackage = (await lines.ListAsync(l => l.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).ToLookup(l => l.PackageId);
        var exchange = await rates.ListAsync(r => r.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        var profitLots = await lots.ListAsync(l => l.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        var impairments = (await schedules.ListAsync(s => s.PerimeterId == perimeter.Id && s.Impairment > 0m, cancellationToken).ConfigureAwait(false))
            .GroupBy(s => (s.NodeId, s.FiscalYear))
            .ToDictionary(g => g.Key, g => g.Sum(s => s.Impairment));

        List<ConsolidationCheckDto> checks = [];
        TreeChecks(checks, rows, tree);
        NodeChecks(checks, perimeter, rows, tree, present, rowsByPackage);

        var nodeRates = new Dictionary<Guid, GroupRates>();
        foreach (var node in rows)
        {
            if (RatesOf(node, perimeter.PresentationCurrency, exchange) is { } found)
            {
                nodeRates[node.Id] = found;
            }
            else
            {
                checks.Add(Check("rates_complete", Error, ok: false, node.Id, ("currency", node.FunctionalCurrency)));
            }
        }

        if (nodeRates.Count == rows.Count)
        {
            checks.Add(Check("rates_complete", Error, ok: true));
        }

        var known = rows.Select(n => n.Id).ToHashSet();
        List<InventoryProfitLot> stray = [.. profitLots.Where(l => !known.Contains(l.SellerNodeId) || !known.Contains(l.BuyerNodeId))];
        checks.AddRange(stray.Select(l => Check("lot_nodes", Error, ok: false, Guid.Empty, ("item", l.ItemReference)) with { NodeId = null }));
        checks.Add(Check("lot_nodes", Error, stray.Count == 0));

        var input = new GroupEngineInput
        {
            Nodes = [.. rows.Select(n => Info(n, tree))],
            Packages = present.ToDictionary(
                p => p.Key,
                p => TrialBalance(rowsByPackage[p.Value.Id])),
            Rates = nodeRates,
            PresentationCurrency = perimeter.PresentationCurrency,
            FxTolerance = perimeter.FxTolerance,
            InTransitTolerance = perimeter.InTransitTolerance,
            Lots = [.. profitLots.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)],
            FiscalYear = perimeter.FiscalYear,
            Impairments = impairments,
        };

        var ready = !checks.Exists(c => !c.Ok && string.Equals(c.Severity, Error, StringComparison.Ordinal));
        if (ready && rows.Count > 0)
        {
            var translations = GroupConsolidationEngine.Translate(input);
            var (_, pairs) = GroupReciprocalEliminator.Eliminate(input, translations);
            checks.AddRange(pairs.Where(p => string.Equals(p.Status, "variance", StringComparison.Ordinal)).Select(VarianceCheck));
        }

        return (new ConsolidationValidationDto { Ready = ready, Checks = checks }, input);
    }
}
