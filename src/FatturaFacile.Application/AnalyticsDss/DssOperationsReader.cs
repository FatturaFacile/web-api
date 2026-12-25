// <copyright file="DssOperationsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the operational side: approved project time, goods issued and products.</summary>
/// <param name="timeEntries">The time entries.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="products">The products.</param>
public sealed class DssOperationsReader(IRepository<PrjTimeEntry> timeEntries, IRepository<StockMovement> movements, IRepository<CatalogProduct> products)
{
    private const int WorkingHoursPerDay = 8;

    private static readonly string[] OutboundWords = ["issue", "sale", "consum", "deliver", "dispatch"];

    /// <summary>Full time equivalents from the approved time, over working days of eight hours.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="time">The approved time.</param>
    /// <returns>The equivalents, or <see langword="null"/> without time.</returns>
    public static DssFte? Fte(DssFilter filter, DssTimeTotals time)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(time);
        var hours = time.BillableHours + time.NonBillableHours;
        if (hours <= 0m)
        {
            return null;
        }

        var workingDays = Enumerable.Range(0, filter.Days)
            .Count(offset => filter.From.AddDays(offset).DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));
        var fte = hours / (Math.Max(workingDays, 1) * WorkingHoursPerDay);
        return new DssFte(
            Math.Round(fte, 4, MidpointRounding.AwayFromZero),
            Math.Round(time.LabourCost / fte * 365m / filter.Days, 4, MidpointRounding.AwayFromZero));
    }

    /// <summary>The approved time of the period.</summary>
    /// <param name="workspace">The workspace.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    internal async Task<DssTimeTotals> TimeAsync(DssWorkspace workspace, CancellationToken cancellationToken)
    {
        var filter = workspace.Filter;
        var (from, to) = (filter.From, filter.To);
        var rows = (await timeEntries.ListAsync(t => t.Status == PrjTimesheetVocabulary.EntryApproved && t.WorkDate >= from && t.WorkDate <= to, cancellationToken).ConfigureAwait(false))
            .Where(t => filter.IncludesEntity(t.CompanyId ?? workspace.Directory.TenantId))
            .ToList();

        return new DssTimeTotals(
            rows.Where(t => t.IsBillable).Sum(t => t.HoursWorked + t.OvertimeHours),
            rows.Where(t => !t.IsBillable).Sum(t => t.HoursWorked + t.OvertimeHours),
            rows.Sum(t => workspace.Convert(t.TotalCost, workspace.Directory.CurrencyOf(t.CompanyId ?? workspace.Directory.TenantId), t.WorkDate)));
    }

    /// <summary>The goods issued in the period; stock has no company, so it belongs to the tenant.</summary>
    /// <param name="workspace">The workspace.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    internal async Task<DssStockTotals> StockAsync(DssWorkspace workspace, CancellationToken cancellationToken)
    {
        var filter = workspace.Filter;
        if (!filter.IncludesEntity(workspace.Directory.TenantId))
        {
            return new DssStockTotals(0m, 0m);
        }

        var start = filter.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = filter.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rows = (await movements.ListAsync(m => m.ExecutedAt >= start && m.ExecutedAt < end, cancellationToken).ConfigureAwait(false))
            .Where(IsOutbound)
            .ToList();
        var costs = await ProductsAsync([.. rows.Where(m => m.ProductId != null).Select(m => m.ProductId!.Value)], cancellationToken).ConfigureAwait(false);

        var value = 0m;
        var variance = 0m;
        foreach (var movement in rows)
        {
            var quantity = Math.Abs(movement.Quantity);
            var total = movement.TotalValuation == 0m ? quantity * movement.UnitCost : Math.Abs(movement.TotalValuation);
            value += total;
            if (quantity > 0m && movement.ProductId is { } product && costs.TryGetValue(product, out var standard))
            {
                variance += total - (standard.Cost * quantity);
            }
        }

        var currency = workspace.Directory.TenantCurrency;
        return new DssStockTotals(workspace.Convert(value, currency, filter.To), workspace.Convert(variance, currency, filter.To));
    }

    /// <summary>The names and standard costs of products.</summary>
    /// <param name="ids">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The products by identifier.</returns>
    internal async Task<IReadOnlyDictionary<Guid, (string Name, decimal Cost)>> ProductsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var rows = await products.ListAsync(p => wanted.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(p => p.Id, p => (p.Name, Cost: p.CostPrice));
    }

    private static bool IsOutbound(StockMovement movement)
    {
        var type = movement.MovementType + " " + movement.Type;
        return string.Equals(movement.Type, StockMovement.Out, StringComparison.Ordinal)
            || movement.Quantity < 0m
            || OutboundWords.Any(word => type.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}
