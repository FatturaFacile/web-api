// <copyright file="ContributionMarginQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Handles <see cref="ContributionMarginQuery"/> (Laravel "ContributionMarginReportService::statement").</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="centers">The centers.</param>
public sealed class ContributionMarginQueryHandler(ReportLedger ledger, IRepository<AnalyticalCenter> centers)
    : IRequestHandler<ContributionMarginQuery, ContributionMarginReportDto>
{
    /// <inheritdoc/>
    public Task<ContributionMarginReportDto> Handle(ContributionMarginQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<Guid?>? Subtree(IReadOnlyDictionary<Guid, HierarchyNode> tree, Guid? center, bool descendants)
    {
        if (center is not { } id)
        {
            return null;
        }

        List<Guid?> ids = [id];
        if (descendants)
        {
            ids.AddRange(CenterHierarchy.DescendantIds(tree, id).Cast<Guid?>());
        }

        return ids;
    }

    private static Func<LedgerRow, Guid?> Dimension(string groupBy) =>
        groupBy switch
        {
            "cost_center" => row => row.CostCenterId,
            "profit_center" => row => row.ProfitCenterId,
            "project" => row => row.ProjectId,
            _ => row => row.ProductLineId,
        };

    private static List<MarginBreakdownDto> Breakdown(IReadOnlyList<LedgerRow> rows, string groupBy)
    {
        var key = Dimension(groupBy);
        var groups = rows
            .Where(row => key(row) is not null)
            .GroupBy(row => key(row)!.Value)
            .OrderBy(group => group.Key.ToString("N"), StringComparer.Ordinal);
        return [.. groups.Select(group => ToBreakdown(groupBy, group.Key, MarginMath.Statement(group)))];
    }

    private static MarginBreakdownDto ToBreakdown(string dimension, Guid id, MarginStatementDto statement) =>
        new()
        {
            Dimension = dimension,
            Id = id,
            OperatingRevenues = statement.OperatingRevenues,
            DirectVariableCosts = statement.DirectVariableCosts,
            ContributionMargin1 = statement.ContributionMargin1,
            ContributionMargin1Pct = statement.ContributionMargin1Pct,
            DirectFixedCosts = statement.DirectFixedCosts,
            ContributionMargin2 = statement.ContributionMargin2,
            ContributionMargin2Pct = statement.ContributionMargin2Pct,
            IndirectCosts = statement.IndirectCosts,
            ApportionedCosts = statement.ApportionedCosts,
            OperatingResult = statement.OperatingResult,
            OperatingResultPct = statement.OperatingResultPct,
            NonOperating = statement.NonOperating,
        };

    private async Task<ContributionMarginReportDto> HandleCoreAsync(ContributionMarginQuery request, CancellationToken cancellationToken)
    {
        var scope = ReportScope.Of(request.Filter);
        var tree = CenterTree.Map(await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false));
        var filter = new LedgerFilter(
            scope.From,
            scope.To,
            Subtree(tree, scope.CostCenterId, scope.IncludeDescendants),
            Subtree(tree, scope.ProfitCenterId, scope.IncludeDescendants),
            scope.ProjectId,
            scope.ProductLineId);
        var rows = await ledger.RowsAsync(filter, cancellationToken).ConfigureAwait(false);
        return new ContributionMarginReportDto
        {
            Filters = new ReportFiltersDto
            {
                From = scope.From,
                To = scope.To,
                CostCenterId = scope.CostCenterId,
                ProfitCenterId = scope.ProfitCenterId,
                ProjectId = scope.ProjectId,
                ProductLineId = scope.ProductLineId,
                IncludeDescendants = scope.IncludeDescendants,
                GroupBy = scope.GroupBy,
            },
            Statement = MarginMath.Statement(rows),
            Breakdown = scope.GroupBy is { } groupBy ? Breakdown(rows, groupBy) : [],
        };
    }
}
