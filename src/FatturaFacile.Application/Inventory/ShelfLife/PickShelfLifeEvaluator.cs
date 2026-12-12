// <copyright file="PickShelfLifeEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Checks the lot of a pick line against the minimum residual shelf life of the customer and against the first-expired-first-out sequence
/// (the legacy "PickShelfLifeService::evaluate").
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="rules">The resolver of the minimum residual shelf life.</param>
/// <param name="engine">The first-expired-first-out engine.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one evaluation: the pick list, item, lot, warehouse and order, the rules and the engine.")]
public sealed class PickShelfLifeEvaluator(
    IRepository<StockPickList> lists,
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<Warehouse> warehouses,
    IRepository<SalesOrder> orders,
    ShelfLifeRuleResolver rules,
    FefoAllocationEngine engine,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The type of a pick list made for a sales order (also accepted in the singular).
    /// </summary>
    public const string SalesOrderOrigin = SalesOrderStockReserver.ReservedForType;

    /// <summary>
    /// The mode of an item that is picked first expired first out and never otherwise.
    /// </summary>
    public const string FefoStrictMode = "fefo_strict";

    private static readonly string[] OriginTypes = [SalesOrderOrigin, "sales_order"];

    /// <summary>
    /// Evaluates a pick line.
    /// </summary>
    /// <param name="line">The pick line.</param>
    /// <param name="salesChannel">The sales channel of the sale, if known.</param>
    /// <param name="shipmentDate">The day of the shipment, or <see langword="null"/> for today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<PickShelfLifeEvaluation> EvaluateAsync(StockPickLine line, string? salesChannel, DateOnly? shipmentDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return EvaluateCoreAsync(line, salesChannel, shipmentDate, cancellationToken);
    }

    private static ShelfLifeLotSummaryDto Summary(StockLot lot, ShelfLifeAssessment assessment) =>
        new(lot.Id, lot.LotNumber, lot.ExpirationDate, lot.BestBeforeDate, assessment.GoverningDate, assessment.RemainingDays, assessment.ResidualPercent, assessment.TrafficLight);

    private static ShelfLifeAssessment AssessmentOf(StockLot lot, StockItem item, DateOnly reference) =>
        ShelfLifeCalculator.Assess(ShelfLifeCalculator.GoverningDate(lot.ExpirationDate, lot.BestBeforeDate, item.ExpiryBasis), lot.ProductionDate ?? lot.ManufacturingDate, item.ShelfLifeDays, reference);

    private static string SeverityOf(IReadOnlyList<ShelfLifeViolationDto> violations) =>
        violations.Any(v => string.Equals(v.Severity, CustomerShelfLifeRule.HardBlock, StringComparison.Ordinal)) ? CustomerShelfLifeRule.HardBlock : CustomerShelfLifeRule.WarnWithOverride;

    private static ShelfLifeViolationDto ShelfLifeViolation(ShelfLifeAssessment assessment, ShelfLifeComplianceResult compliance, ShelfLifeRequirement requirement) =>
        new(AllocationOverrideLog.ShelfLifeViolation, requirement.EnforcementMode, compliance.FailedOn, assessment.RemainingDays, assessment.ResidualPercent, requirement.MinResidualDays, requirement.MinResidualPercent, RecommendedLotId: null, RecommendedExpiry: null, SelectedExpiry: null);

    private async Task<PickShelfLifeEvaluation> EvaluateCoreAsync(StockPickLine line, string? salesChannel, DateOnly? shipmentDate, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(line.StockPickListId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), line.StockPickListId);
        var item = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), line.StockItemId);
        var order = await OrderOfAsync(list, cancellationToken).ConfigureAwait(false);
        var requirement = await rules.ResolveAsync(item, order?.ContactId, salesChannel, cancellationToken).ConfigureAwait(false);
        var reference = ShelfLifeRuleResolver.ReferenceDate(requirement, order, shipmentDate ?? DateOnly.FromDateTime(clock.UtcNow));
        var context = new PickShelfLifeContextDto(order?.Id, order?.ContactId, salesChannel, reference);
        var lot = line.LotId is { } lotId ? await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) : null;
        if (lot is null)
        {
            return new PickShelfLifeEvaluation(Severity: null, [], SelectedLot: null, RecommendedLot: null, requirement, context);
        }

        var assessment = AssessmentOf(lot, item, reference);
        var selected = Summary(lot, assessment);
        var violations = new List<ShelfLifeViolationDto>();
        var compliance = ShelfLifeCalculator.Compliance(assessment, requirement);
        if (!compliance.Compliant)
        {
            violations.Add(ShelfLifeViolation(assessment, compliance, requirement));
        }

        var recommended = await EarlierLotAsync(list, item, lot, (requirement, reference), cancellationToken).ConfigureAwait(false);
        if (recommended is not null)
        {
            var severity = string.Equals(item.ShelfLifeTrackingMode, FefoStrictMode, StringComparison.Ordinal) ? CustomerShelfLifeRule.HardBlock : CustomerShelfLifeRule.WarnWithOverride;
            violations.Add(new ShelfLifeViolationDto(AllocationOverrideLog.FefoSequenceViolation, severity, FailedOn: null, RemainingDays: null, ResidualPercent: null, RequiredDays: null, RequiredPercent: null, recommended.LotId, recommended.GoverningDate, assessment.GoverningDate));
        }

        return new PickShelfLifeEvaluation(violations.Count == 0 ? null : SeverityOf(violations), violations, selected, recommended, requirement, context);
    }

    private Task<SalesOrder?> OrderOfAsync(StockPickList list, CancellationToken cancellationToken) =>
        list.OriginDocumentId is { } orderId && OriginTypes.Contains(list.OriginDocumentType, StringComparer.Ordinal)
            ? orders.GetByIdAsync(orderId, cancellationToken)
            : Task.FromResult<SalesOrder?>(null);

    private async Task<ShelfLifeLotSummaryDto?> EarlierLotAsync(StockPickList list, StockItem item, StockLot selected, (ShelfLifeRequirement Requirement, DateOnly Reference) rule, CancellationToken cancellationToken)
    {
        var warehouse = await warehouses.GetByIdAsync(list.WarehouseId, cancellationToken).ConfigureAwait(false);
        if (warehouse is null || !string.Equals(StockAllocationPlanner.StrategyFor(item, warehouse), StockAllocationPlanner.Fefo, StringComparison.Ordinal))
        {
            return null;
        }

        var selectedDate = ShelfLifeCalculator.GoverningDate(selected.ExpirationDate, selected.BestBeforeDate, item.ExpiryBasis);
        foreach (var row in await engine.EligibleInOrderAsync(item, warehouse, rule.Requirement, rule.Reference, cancellationToken).ConfigureAwait(false))
        {
            if (row.Lot is not { } lot || lot.Id == selected.Id)
            {
                continue;
            }

            var date = ShelfLifeCalculator.GoverningDate(lot.ExpirationDate, lot.BestBeforeDate, item.ExpiryBasis);
            return date is null || (selectedDate is not null && date >= selectedDate) ? null : Summary(lot, row.Assessment ?? AssessmentOf(lot, item, rule.Reference));
        }

        return null;
    }
}
