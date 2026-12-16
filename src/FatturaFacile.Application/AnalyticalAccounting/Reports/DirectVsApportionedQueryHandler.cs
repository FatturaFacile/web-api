// <copyright file="DirectVsApportionedQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Handles <see cref="DirectVsApportionedQuery"/> (Laravel "DirectVsApportionedReportService::compare").</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="centers">The centers.</param>
public sealed class DirectVsApportionedQueryHandler(ReportLedger ledger, IRepository<AnalyticalCenter> centers)
    : IRequestHandler<DirectVsApportionedQuery, DirectVsApportionedReportDto>
{
    private static readonly string[] CostElements = ["VARIABLE_DIRECT", "FIXED_DIRECT", "INDIRECT_AUXILIARY"];

    /// <inheritdoc/>
    public Task<DirectVsApportionedReportDto> Handle(DirectVsApportionedQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, Figures> PerCenter(IReadOnlyList<LedgerRow> rows)
    {
        var per = new Dictionary<Guid, Figures>();
        foreach (var row in rows)
        {
            var isApportion = string.Equals(row.EntryType, AnalyticalEntryTypes.StepDownApportionment, StringComparison.Ordinal);
            var figure = new Figures(row.Amount, 0m, 0m);
            if (isApportion)
            {
                figure = row.Amount >= 0m ? new Figures(0m, row.Amount, 0m) : new Figures(0m, 0m, -row.Amount);
            }

            foreach (var center in new[] { row.CostCenterId, row.ProfitCenterId }.OfType<Guid>())
            {
                per[center] = per.GetValueOrDefault(center, Figures.Zero) + figure;
            }
        }

        return per;
    }

    private static Figures Rollup(Guid id, Dictionary<Guid, Figures> per, ILookup<Guid, Guid> children, HashSet<Guid> visited)
    {
        var sum = per.GetValueOrDefault(id, Figures.Zero);
        if (!visited.Add(id))
        {
            return sum;
        }

        foreach (var child in children[id])
        {
            sum += Rollup(child, per, children, visited);
        }

        return sum;
    }

    private static ComparisonRowDto Row(AnalyticalCenter center, Figures figures)
    {
        var net = figures.Direct + figures.Inflow - figures.Outflow;
        var variance = net - figures.Direct;
        return new ComparisonRowDto
        {
            CenterId = center.Id,
            Code = center.Code,
            Name = center.Name,
            CenterType = center.CenterType,
            Depth = center.Depth,
            DirectCost = Math.Round(figures.Direct, 2, MidpointRounding.AwayFromZero),
            ApportionedIn = Math.Round(figures.Inflow, 2, MidpointRounding.AwayFromZero),
            ApportionedOut = Math.Round(figures.Outflow, 2, MidpointRounding.AwayFromZero),
            NetCost = Math.Round(net, 2, MidpointRounding.AwayFromZero),
            Variance = Math.Round(variance, 2, MidpointRounding.AwayFromZero),
            VariancePct = AnalyticalMoney.Percent(variance, figures.Direct),
        };
    }

    private async Task<DirectVsApportionedReportDto> HandleCoreAsync(DirectVsApportionedQuery request, CancellationToken cancellationToken)
    {
        var scope = ReportScope.Of(request.Filter);
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var rows = await ledger.RowsAsync(new LedgerFilter(scope.From, scope.To, Elements: CostElements), cancellationToken).ConfigureAwait(false);
        var per = PerCenter(rows);
        var ordered = CenterTree.DepthFirst(CenterTree.Ordered(all, activeOnly: false));
        var tree = CenterTree.Map(all);
        HashSet<Guid>? only = null;
        if (scope.CenterId is { } center)
        {
            only = [center];
            if (scope.IncludeDescendants)
            {
                only.UnionWith(CenterHierarchy.DescendantIds(tree, center));
            }
        }

        var children = ordered.Where(c => c.ParentId is not null).ToLookup(c => c.ParentId!.Value, c => c.Id);

        var lines = new List<ComparisonRowDto>();
        var totals = Figures.Zero;
        foreach (var node in ordered.Where(c => only?.Contains(c.Id) ?? true))
        {
            var own = per.GetValueOrDefault(node.Id, Figures.Zero);
            if (own == Figures.Zero && !scope.IncludeDescendants)
            {
                continue;
            }

            lines.Add(Row(node, scope.IncludeDescendants ? Rollup(node.Id, per, children, []) : own));
            totals += own;
        }

        var totalNet = totals.Direct + totals.Inflow - totals.Outflow;
        return new DirectVsApportionedReportDto
        {
            Rows = [.. lines.Select(row => row with { SharePct = AnalyticalMoney.Percent(row.NetCost, totalNet) })],
            Totals = new ComparisonTotalsDto
            {
                DirectCost = Math.Round(totals.Direct, 2, MidpointRounding.AwayFromZero),
                ApportionedIn = Math.Round(totals.Inflow, 2, MidpointRounding.AwayFromZero),
                ApportionedOut = Math.Round(totals.Outflow, 2, MidpointRounding.AwayFromZero),
                NetCost = Math.Round(totalNet, 2, MidpointRounding.AwayFromZero),
            },
        };
    }

    private readonly record struct Figures(decimal Direct, decimal Inflow, decimal Outflow)
    {
        public static Figures Zero => new(0m, 0m, 0m);

        public static Figures operator +(Figures left, Figures right) =>
            new(left.Direct + right.Direct, left.Inflow + right.Inflow, left.Outflow + right.Outflow);
    }
}
