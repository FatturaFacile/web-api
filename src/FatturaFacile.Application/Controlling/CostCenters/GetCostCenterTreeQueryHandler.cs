// <copyright file="GetCostCenterTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Handles <see cref="GetCostCenterTreeQuery"/>.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="entries">The postings of the analytical ledger.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetCostCenterTreeQueryHandler(IRepository<ControllingCostCenter> centers, IRepository<ControllingLedgerEntry> entries, IQueryExecutor executor)
    : IRequestHandler<GetCostCenterTreeQuery, IReadOnlyList<CostCenterTreeNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CostCenterTreeNodeDto>> Handle(GetCostCenterTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CostCenterFiguresDto Figures(IEnumerable<PostingRow> rows)
    {
        var revenue = 0m;
        var direct = 0m;
        var received = 0m;
        var sent = 0m;
        foreach (var row in rows)
        {
            if (string.Equals(row.SourceType, ControllingContract.AllocationSource, StringComparison.Ordinal))
            {
                received += row.Amount > 0m ? row.Amount : 0m;
                sent += row.Amount < 0m ? -row.Amount : 0m;
            }
            else if (string.Equals(row.NatureType, ControllingContract.RevenueNature, StringComparison.Ordinal))
            {
                revenue += row.Amount;
            }
            else
            {
                direct += row.Amount;
            }
        }

        return new CostCenterFiguresDto
        {
            Revenue = ControllingMath.Amount(revenue),
            DirectCosts = ControllingMath.Amount(direct),
            AllocationsIn = ControllingMath.Amount(received),
            AllocationsOut = ControllingMath.Amount(sent),
        };
    }

    private async Task<IReadOnlyList<CostCenterTreeNodeDto>> HandleCoreAsync(GetCostCenterTreeQuery request, CancellationToken cancellationToken)
    {
        var year = int.Parse(request.FiscalYear!, CultureInfo.InvariantCulture);
        var from = string.IsNullOrWhiteSpace(request.FromMonth) ? 1 : int.Parse(request.FromMonth, CultureInfo.InvariantCulture);
        var to = string.IsNullOrWhiteSpace(request.ToMonth) ? 12 : int.Parse(request.ToMonth, CultureInfo.InvariantCulture);
        var postings = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.CostCenterId != null && e.FiscalYear == year && e.FiscalMonth >= from && e.FiscalMonth <= to)
                .Select(e => new PostingRow(e.CostCenterId!.Value, e.SourceType, e.NatureType, e.Amount)),
            cancellationToken).ConfigureAwait(false);
        var figures = postings.GroupBy(p => p.CostCenterId).ToDictionary(g => g.Key, Figures);
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return CostCenterTree.Build(all.ToList(), figures);
    }

    private sealed record PostingRow(Guid CostCenterId, string SourceType, string NatureType, decimal Amount);
}
