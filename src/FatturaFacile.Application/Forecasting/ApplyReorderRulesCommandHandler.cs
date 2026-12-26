// <copyright file="ApplyReorderRulesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Handles <see cref="ApplyReorderRulesCommand"/>: the reorder rule of the product in the warehouse and the safety stock of its
/// manufacturing items take the recommended values, and the audit ledger records each forecast.
/// </summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="rules">The reorder rules.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="manufacturingItems">The planning items.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class ApplyReorderRulesCommandHandler(
    IRepository<SkuDemandForecast> forecasts,
    IRepository<StockItem> stockItems,
    IRepository<StockReorderRule> rules,
    IRepository<Warehouse> warehouses,
    IRepository<ManufacturingItem> manufacturingItems,
    IAuditLedger audit,
    IDateTimeProvider clock) : IRequestHandler<ApplyReorderRulesCommand, IReadOnlyList<AppliedReorderRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AppliedReorderRuleDto>> Handle(ApplyReorderRulesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AppliedReorderRuleDto>> HandleCoreAsync(ApplyReorderRulesCommand command, CancellationToken cancellationToken)
    {
        var selected = await SelectAsync(command, cancellationToken).ConfigureAwait(false);
        Dictionary<(Guid Item, Guid Warehouse), StockReorderRule> touched = [];
        List<AppliedReorderRuleDto> applied = [];
        foreach (var forecast in selected)
        {
            var productId = forecast.ProductId;
            var items = await stockItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false);
            var item = items.OrderBy(i => i.Id).FirstOrDefault() ?? throw ForecastingErrors.NoStockItem(productId.ToString("D"));
            var (rule, before) = await RuleAsync(touched, item.Id, forecast.WarehouseId, cancellationToken).ConfigureAwait(false);
            var point = InventoryMath.Quantity(forecast.RecommendedReorderPoint);
            var safety = InventoryMath.Quantity(forecast.RecommendedSafetyStock);
            var maximum = InventoryMath.Quantity(Math.Max(rule.MaxStockLevel, forecast.RecommendedReorderPoint + forecast.PredictedDemandQty));
            var quantity = before is null ? InventoryMath.Quantity(Math.Max(1m, Math.Ceiling(forecast.PredictedDemandQty))) : rule.EconomicOrderQuantity;
            rule.SetLevels(safety, point, maximum, quantity);
            var leadTime = (int)Math.Clamp(Math.Round(forecast.SupplierLeadTimeAvgDays, MidpointRounding.AwayFromZero), 0m, StockReorderRule.MaxLeadTimeDays);
            rule.SetSupply(leadTime, rule.PreferredSupplierId, rule.AutoTriggerRequisition);

            var itemId = item.Id;
            var planning = await manufacturingItems.ListAsync(m => m.StockItemId == itemId || m.ProductId == productId, cancellationToken).ConfigureAwait(false);
            foreach (var planned in planning)
            {
                planned.SafetyStock = safety;
                manufacturingItems.Update(planned);
            }

            forecast.AppliedToWmsAt = clock.UtcNow;
            forecasts.Update(forecast);
            await audit.AppendAsync(
                new AppendAuditEntry(
                    "FORECASTING",
                    "REORDER_RULES_APPLIED",
                    nameof(SkuDemandForecast),
                    forecast.Id.ToString("D"),
                    before,
                    new Dictionary<string, object?>(StringComparer.Ordinal)
                    {
                        ["warehouse_id"] = forecast.WarehouseId,
                        ["reorder_point"] = point,
                        ["safety_stock"] = safety,
                        ["reorder_rule_id"] = rule.Id,
                        ["planning_items_updated"] = planning.Count,
                    }),
                cancellationToken).ConfigureAwait(false);
            applied.Add(new AppliedReorderRuleDto
            {
                ForecastId = forecast.Id,
                ProductId = productId,
                WarehouseId = forecast.WarehouseId,
                ReorderPoint = point,
                SafetyStock = safety,
                ReorderRuleId = rule.Id,
                PlanningItemsUpdated = planning.Count,
            });
        }

        return applied;
    }

    private async Task<(StockReorderRule Rule, IReadOnlyDictionary<string, object?>? Before)> RuleAsync(
        Dictionary<(Guid Item, Guid Warehouse), StockReorderRule> touched,
        Guid itemId,
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (!touched.TryGetValue((itemId, warehouseId), out var rule))
        {
            var found = await rules.ListAsync(r => r.StockItemId == itemId && r.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
            if (found.Count == 0)
            {
                var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw ForecastingErrors.ForecastNotFound();
                rule = new StockReorderRule(warehouseId, itemId);
                rule.AssignCompany(warehouse.CompanyId);
                await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
                touched.Add((itemId, warehouseId), rule);
                return (rule, null);
            }

            rule = found[0];
            rules.Update(rule);
            touched.Add((itemId, warehouseId), rule);
        }

        return (rule, new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["reorder_point"] = rule.ReorderPoint,
            ["min_stock_level"] = rule.MinStockLevel,
        });
    }

    private async Task<IReadOnlyList<SkuDemandForecast>> SelectAsync(ApplyReorderRulesCommand command, CancellationToken cancellationToken)
    {
        var ids = (command.ForecastIds ?? []).OfType<Guid>().Distinct().ToArray();
        var named = await forecasts.ListAsync(f => ids.Contains(f.Id), cancellationToken).ConfigureAwait(false);
        if (named.Count != ids.Length)
        {
            throw ForecastingErrors.ForecastNotFound();
        }

        var productIds = (command.ProductIds ?? []).OfType<Guid>().Distinct().ToArray();
        var latest = (await forecasts.ListAsync(f => productIds.Contains(f.ProductId), cancellationToken).ConfigureAwait(false))
            .GroupBy(f => (f.ProductId, f.WarehouseId))
            .Select(g => g.OrderByDescending(f => f.ForecastPeriodStart).ThenByDescending(f => f.Id).First());
        var selected = named.Concat(latest).DistinctBy(f => f.Id).OrderBy(f => f.Id).ToList();
        return selected.Count == 0 ? throw ForecastingErrors.NothingToApply() : selected;
    }
}
